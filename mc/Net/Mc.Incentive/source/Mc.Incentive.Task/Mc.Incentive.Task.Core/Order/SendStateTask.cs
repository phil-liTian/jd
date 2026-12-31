using Mc.Incentive.Entity;
using Mc.Incentive.Entity.Record;
using Mc.Incentive.Task.Code;
using Mc.Incentive.Task.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Core.Order
{
    /// <summary>
    /// 订单总的赠品发送状态自动变更
    /// </summary>
    public class SendStateTask
    {
        #region GetInstance
        private static readonly Lazy<SendStateTask> _lazy = new Lazy<SendStateTask>(() => { return new SendStateTask(); });
        public static SendStateTask GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        #endregion

        /// <summary>
        /// 重试次数
        /// </summary>
        private const int EXECUTECOUNT = 2;
        /// <summary>
        /// 重试间隔
        /// </summary>
        private const int INTERVALSECONDS = 60;
        /// <summary>
        /// 每批次获取的数据条数
        /// </summary>
        private const int LIMIT = 100;

        /// <summary>
        /// 变更订单总的赠品发放状态
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task SendStateUpdate()
        {
            var nowTime = DateTime.Now;
            var sendStateTaskList = await IncentiveOrderService.GetInstance.GetOrderPoolList(Entity.Other.PoolTaskType.OrderSendState, EXECUTECOUNT
                , INTERVALSECONDS, LIMIT);
            if (sendStateTaskList == null || !sendStateTaskList.Any()) { return; }

            var orderIDs = sendStateTaskList.Select(x => x.OrderID);
            var orderItemList = await IncentiveOrderService.GetInstance.GetOrderItemListByOrderIDs(orderIDs);
            var orderItem_Dic = orderItemList.GroupBy(x => x.OrderID).ToDictionary(x => x.Key);
            /*
             * 订单总的赠品发送状态变更规则如下：
             * 1. 若其所有订单子项中的所有赠品的状态都处于“发送成功”，则总状态为“发送成功”
             * 2. 若其所有订单子项中的所有赠品的状态都处于“发送失败”，则总状态为“发送失败”
             * 3. 若其所有订单子项中的部分赠品状态处于“发送成功”、部分赠品状态处于“发送失败”，则总状态为“部分成功”
             * 注：总状态“待发送”和“发送中”由自动发放赠品服务处理，此处不管
             */
            //是否全部成功（默认：是）
            var isAllSuccess = true;
            //是否全部失败（默认：是）
            var isAllFail = true;
            foreach (var orderIDKey in orderItem_Dic.Keys)
            {
                var orderItemValus = orderItem_Dic[orderIDKey];
                foreach (var orderItem in orderItemValus)
                {
                    var checkTup = CheckOrderItemSend(orderItem);
                    isAllSuccess = isAllSuccess && checkTup.Item1;
                    isAllFail = isAllFail && checkTup.Item2;
                }
                string request = "订单总发送赠品状态自动更新";
                #region 更新订单总的发送状态
                Enum.OrderSendStateType sendState = Enum.OrderSendStateType.PartialSuccess;
                if (isAllSuccess)
                {
                    sendState = Enum.OrderSendStateType.SendSuccess;
                }
                if (isAllFail)
                {
                    sendState = Enum.OrderSendStateType.SendFail;
                }
                string response = "订单总发送状态：" + sendState.Desc();
                IncentiveOrder order = await IncentiveOrderService.GetInstance.UpdateBySend(orderIDKey, sendState);
                #endregion

                #region 记录订单生命周期
                if (orderItemValus != null && orderItemValus.Any())
                {
                    await AddOrderLifeCycle(order, nowTime);
                }
                #endregion

                //批量更新当前执行的所有订单任务池的任务状态
                var orderPoolIDs = sendStateTaskList.Select(x => x.ID);
                await IncentiveOrderService.GetInstance.UpdateOrderPoolTaskBranch(orderPoolIDs, request, response, Enum.StateType.Deleted);
            }
        }

        #region 检查订单子项中的所有赠品发放状态
        /// <summary>
        /// 检查订单子项中的所有赠品发放状态
        /// key：isAllSuccess  
        /// value：isAllFail
        /// </summary>
        /// <param name="orderItem">订单子项实体</param>
        /// <returns></returns>
        private Tuple<bool, bool> CheckOrderItemSend(IncentiveOrderItem orderItem)
        {
            //是否全部成功（默认：是）
            var isAllSuccess = true;
            //是否全部失败（默认：是）
            var isAllFail = true;

            //如果有积分赠品
            if (orderItem.SendScore != null && !string.IsNullOrEmpty(orderItem.SendScore.ScoreNumber))
            {
                if (orderItem.SendScore.SendState == Enum.SendStateType.SendSuccess)
                {
                    isAllFail = false;
                }
                else
                {
                    isAllSuccess = false;
                }
            }
            //如果有抽奖机会赠品
            if (orderItem.SendLotteryList != null && orderItem.SendLotteryList.Any())
            {
                var sendItemFailList = orderItem.SendLotteryList.Where(x => x.SendState == Enum.SendStateType.SendFail);
                if (sendItemFailList == null || !sendItemFailList.Any())
                {
                    isAllFail = false;
                }
                else
                {
                    isAllSuccess = false;
                }
            }
            //如果有卡券赠品
            if (orderItem.SendCouponList != null && orderItem.SendCouponList.Any())
            {
                var sendItemFailList = orderItem.SendCouponList.Where(x => x.SendState == Enum.SendStateType.SendFail);
                if (sendItemFailList == null || !sendItemFailList.Any())
                {
                    isAllFail = false;
                }
                else
                {
                    isAllSuccess = false;
                }
            }

            return new Tuple<bool, bool>(isAllSuccess, isAllFail);
        }
        #endregion

        #region 添加订单生命周期
        /// <summary>
        /// 添加订单生命周期
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task AddOrderLifeCycle(IncentiveOrder order, DateTime nowTime)
        {
            OrderLifeCycle orderLifeModel = new OrderLifeCycle()
            {
                MallID = order.MallID,
                OrderID = order.ID,
                OrderNumber = order.OrderNumber,
                OrderOperationType = Enum.OrderOperationType.OrderSendStateChange,
                OperatingMsg = "自动更新订单总的发送状态",
                OperatingTime = nowTime
            };
            await IncentiveOrderService.GetInstance.AddOrderLife(orderLifeModel);
        }
        #endregion
    }
}
