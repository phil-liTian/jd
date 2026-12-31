using Mc.Incentive.Task.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Core.Order.SendGift
{
    /// <summary>
    /// 发放失败的订单赠品任务处理
    /// </summary>
    [Obsolete]
    public class GiftFailTask
    {
        #region Init
        private static readonly Lazy<GiftFailTask> _lazy = new Lazy<GiftFailTask>(() => { return new GiftFailTask(); });
        public static GiftFailTask GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        #endregion

        /// <summary>
        /// 处理发放赠品报错的订单（避免该订单的所有赠品一直处于“等待发放”状态）
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdateGiftFail()
        {
            var list = await IncentiveOrderService.GetInstance.GetOGFTListByWait(1, 10, 20);
            if (list == null || list.Count == 0)
            {
                return;
            }
            var orderIDs = list.Select(x => x.OrderID);
            var orderList = await IncentiveOrderService.GetInstance.GetWaitListByIDs(orderIDs);
            var orderItemList = await IncentiveOrderService.GetInstance.GetOrderItemListByOrderIDs(orderIDs);
            if (orderList == null || orderList.Count == 0 || orderItemList == null || orderItemList.Count == 0)
            {
                return;
            }
            var nowTime = DateTime.Now;
            try
            {
                foreach (var orderItem in orderItemList)
                {
                    bool isUpdateOrderSend = false;
                    #region 积分
                    var sendScore = orderItem.SendScore;
                    if (sendScore != null && !string.IsNullOrEmpty(sendScore.ScoreNumber) && sendScore.SendState == Enum.SendStateType.SendWait)
                    {
                        isUpdateOrderSend = true;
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
                                isUpdateOrderSend = true;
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
                                isUpdateOrderSend = true;
                                sendCoupon.SendState = Enum.SendStateType.SendFail;
                                sendCoupon.SendMsg = "系统异常";
                                sendCoupon.SendTime = nowTime;
                                await IncentiveOrderService.GetInstance.UpdateBySendCoupon(orderItem.OrderID, sendCoupon);
                            }
                        }
                    }
                    #endregion

                    if (isUpdateOrderSend)
                    {
                        var order = orderList.FirstOrDefault(x => x.ID == orderItem.OrderID);
                        #region 修改“订单总发送状态调整任务”，重新去判定订单总的发送状态
                        //注：本来应该根据Order来的，但此处根据OrderItem来也没关系，不会重复添加数据的
                        string id = string.Format("{0}_{1}", Entity.Other.PoolTaskType.OrderSendState.ToString(), order.ID);
                        await IncentiveOrderService.GetInstance.AddSendState(id, order.ID, order.MallID);
                        #endregion
                    }
                }
            }
            catch (Exception ex)
            {
                Mc.Log.Log4Helper.GetInstance.Error("[1]GiftFailTask Error，{0}", ex.ToString());
            }
            #region 标记取出的任务为“已处理”
            foreach (var item in list)
            {
                item.Desc = "处理完成";
                item.State = Enum.StateType.Deleted;
                item.UpdateTime = nowTime;
                await IncentiveOrderService.GetInstance.UpdateOGFTProcess(item);
            }
            #endregion
        }
    }
}
