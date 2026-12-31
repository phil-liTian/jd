using Mc.ClientUser.Service.ContractModel;
using Mc.Incentive.Entity;
using Mc.Incentive.Entity.Other;
using Mc.Incentive.Task.Repository.Other;
using Mc.Incentive.Task.Service;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Mc.Incentive.Task.Core.Order
{
    /// <summary>
    /// 自动发放满赠赠品
    /// </summary>
    public class SendGiftTask
    {
        #region GetInstance
        private static readonly Lazy<SendGiftTask> _lazy = new Lazy<SendGiftTask>(() => { return new SendGiftTask(); });
        public static SendGiftTask GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private SendGiftTask() { }
        #endregion

        #region Repository Init
        /// <summary>
        /// 满赠订单任务表
        /// </summary>
        private static OrderPoolTaskRepositoryAsync orderPoolRepAsync
        {
            get { return RepositoryContainer.Resolve<OrderPoolTaskRepositoryAsync>(); }
        }
        #endregion

        /// <summary>
        /// 重试执行次数
        /// </summary>
        private const int EXECUTECOUNT = 2;
        /// <summary>
        /// 重试间隔（单位：秒）
        /// </summary>
        private const int INTERVALSECONDS = 120;

        /// <summary>
        /// 每批次获取的任务条数
        /// </summary>
        private const int LIMIT = 100;

        /// <summary>
        /// 获取需要发放赠品的订单任务
        /// </summary>
        public async System.Threading.Tasks.Task GetOrderSend()
        {
            var orderTaskList = await IncentiveOrderService.GetInstance.GetOrderPoolList(PoolTaskType.SendGift, EXECUTECOUNT, INTERVALSECONDS, LIMIT);
            if (orderTaskList == null || orderTaskList.Count == 0) { return; }

            //锁定这批准备执行的任务
            await IncentiveOrderService.GetInstance.SetOrderPoolManyLock(orderTaskList.Select(x => x.ID));

            foreach (var orderPayTask in orderTaskList)
            {
                await ToSend(orderPayTask);
            }
        }

        /// <summary>
        /// 发放赠品
        /// </summary>
        /// <param name="orderTask">订单任务</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task ToSend(OrderPoolTask orderTask)
        {
            var nowTime = DateTime.Now;
            orderTask.ExecuteCount += 1;

            var order = await IncentiveOrderService.GetInstance.GetOrderByID(orderTask.OrderID);

            //发放赠品
            await GetAllBySend(order, orderTask, nowTime);

            #region 更新订单任务池的执行状态
            //在修改时直接设置
            //orderTask.IsLock = false;
            //orderTask.LockTime = nowTime;
            //orderTask.UpdateTime = nowTime;
            await IncentiveOrderService.GetInstance.UpdateOrderPoolTask(orderTask);
            #endregion

            #region 当任务执行完成时，处理“等待发送”状态的赠品（注：发送报错时就可能会有此情况）
            if (orderTask.State == Enum.StateType.Deleted)
            {
                await SendMaxHandle(order.ID, orderTask);
            }
            #endregion
        }

        #region 调用发放赠品接口
        /// <summary>
        /// 调用赠品发放接口
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <param name="orderTask">订单任务实体</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task GetAllBySend(IncentiveOrder order, OrderPoolTask orderTask, DateTime nowTime)
        {
            var incentiveRequest = new Incentive.Service.ContractModel.DTO.V1.Order.GetAllBySendParam()
            {
                MallID = orderTask.MallID,
                OrderID = order.ID,
                SendState = Enum.SendStateType.SendWait,
                SendTime = nowTime,
                UserID = order.UserID,
                OperatingMsg = "赠品自动发放（发放所有赠品）"
            };
            orderTask.Request += Newtonsoft.Json.JsonConvert.SerializeObject(incentiveRequest);
            try
            {
                var incentiveResponse = await Incentive.Service.Client.APIClient.GetInstance.GetAllBySendAsync(incentiveRequest);
                if (incentiveResponse.Code == Incentive.Service.Code.ServiceCode.Success)
                {
                    orderTask.State = Enum.StateType.Deleted;
                    orderTask.Response = String.Format("赠品自动发放流程完成（{0}）", Newtonsoft.Json.JsonConvert.SerializeObject(incentiveResponse));
                }
                else
                {
                    orderTask.Response = incentiveResponse.Message;
                }
            }
            catch (Exception ex)
            {
                Mc.Log.Log4Helper.GetInstance.Error("[1]SendGiftTask Error，{0}", ex.ToString());
                orderTask.Response = ex.ToString();
            }
            finally
            {
                //当执行已达最大次数且该任务还未执行完时，直接将该任务状态置为：“完成”（注：完成不代表执行成功）
                if (orderTask.ExecuteCount >= EXECUTECOUNT && orderTask.State == Enum.StateType.Normal)
                {
                    orderTask.State = Enum.StateType.Deleted;
                }
            }
        }
        #endregion

        #region 处理已达到任务最大执行次数的未完成任务
        /// <summary>
        /// 处理已达到任务最大执行次数的未完成任务（将发放赠品任务的状态置为“完成”，将订单明细中处于“等待发送”的赠品状态改为“发送失败”）
        /// 注：发放赠品任务执行完成，不一定就是成功的，也有可能是失败了且达到最大执行次数的
        /// </summary>
        /// <param name="orderID">主订单ID</param>
        /// <param name="orderTask">订单赠品发放任务实体</param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task SendMaxHandle(long orderID, OrderPoolTask orderTask)
        {
            var nowTime = DateTime.Now;

            var orderItemList = await IncentiveOrderService.GetInstance.GetOrderItemList(orderID);
            //需要去更新订单总状态（false：不需要更新订单总的发送状态，true：需要更新）
            bool isUpdateSendState = false;

            foreach (var orderItem in orderItemList)
            {
                #region 积分
                var sendScore = orderItem.SendScore;
                if (sendScore != null && !string.IsNullOrEmpty(sendScore.ScoreNumber) && sendScore.SendState == Enum.SendStateType.SendWait)
                {
                    isUpdateSendState = true;
                    sendScore.SendState = Enum.SendStateType.SendFail;
                    sendScore.SendMsg = "系统异常";
                    sendScore.SendTime = nowTime;
                    await IncentiveOrderService.GetInstance.UpdateBySendScore(orderItem.OrderID, sendScore);
                }
                #endregion
                #region 抽奖机会
                var sendLotteryList = orderItem.SendLotteryList;
                if (sendLotteryList != null && sendLotteryList.Any())
                {
                    foreach (var sendLottery in sendLotteryList)
                    {
                        if (sendLottery.SendState == Enum.SendStateType.SendWait)
                        {
                            isUpdateSendState = true;
                            sendLottery.SendState = Enum.SendStateType.SendFail;
                            sendLottery.SendMsg = "系统异常";
                            sendLottery.SendTime = nowTime;
                            await IncentiveOrderService.GetInstance.UpdateBySendLottery(orderItem.OrderID, sendLottery);
                        }
                    }
                }
                #endregion
                #region 卡券
                var sendCouponList = orderItem.SendCouponList;
                if (sendCouponList != null && sendCouponList.Any())
                {
                    foreach (var sendCoupon in sendCouponList)
                    {
                        if (sendCoupon.SendState == Enum.SendStateType.SendWait)
                        {
                            isUpdateSendState = true;
                            sendCoupon.SendState = Enum.SendStateType.SendFail;
                            sendCoupon.SendMsg = "系统异常";
                            sendCoupon.SendTime = nowTime;
                            await IncentiveOrderService.GetInstance.UpdateBySendCoupon(orderItem.OrderID, sendCoupon);
                        }
                    }
                }
                #endregion
            }
            //如果有赠品的发送状态被更改，则需要去更新订单总的发送状态
            if (isUpdateSendState)
            {
                string id = string.Format("{0}_{1}", Entity.Other.PoolTaskType.OrderSendState.ToString(), orderID);
                await orderPoolRepAsync.AddSendState(id, orderID, orderTask.MallID);
            }
        }
        #endregion
    }
}
