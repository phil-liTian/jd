using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository
{
    /// <summary>
    /// 订单
    /// </summary>
    public class PromotionOrderRepo : MallSPBaseRepository_Mongo<PromotionOrder, long>
    {
        /// <summary>
        /// 通过ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<PromotionOrder> Get(long id)
        {
            return await base.GetAsync(id: id);
        }

        #region 活动订单修改时配置订单log
        /// <summary>
        /// 活动订单修改
        /// </summary>
        /// <param name="id">订单ID</param>
        /// <param name="type">修改值(1:积分；2:支付；3:发券；4:订单状态；5:报名结果；6:修改发券状态以及订单状态)</param>
        /// <param name="bonusStatus">积分状态</param>
        /// <param name="payCenterOrderID">支付订单编号</param>
        /// <param name="payChannel">支付渠道</param>
        /// <param name="payStatus">支付状态</param>
        /// <param name="couponStatus">发券状态</param>
        /// <param name="orderStatus">订单状态</param>
        /// <param name="signStatus">报名状态</param>
        /// <returns></returns>
        public async Task<Tuple<PromotionOrderLog, bool>> ModifyOrderStatus(long id, int type, PromotionBonusStatus bonusStatus = PromotionBonusStatus.None,
            string payCenterOrderID = "", PayCenter.Enum.PayChannel payChannel = PayCenter.Enum.PayChannel.None, PromotionPayState payStatus = PromotionPayState.None,
            PromotionCouponStatus couponStatus = PromotionCouponStatus.None, PromotionOrderStatus orderStatus = PromotionOrderStatus.None, 
            PromotionSignStatus signStatus = PromotionSignStatus.None)
        {
            var filter = Filter.Eq(nameof(PromotionOrder.ID), id);
            var update = Update.Set(nameof(PromotionOrder.UpdateTime), DateTime.Now);
            switch (type)
            {
                case 1://积分
                    update = update.Set(nameof(PromotionOrder.BonusStatus), bonusStatus);
                    break;
                case 2://支付
                    update = update.Set(nameof(PromotionOrder.PayCenterOrderID), payCenterOrderID).Set(nameof(PromotionOrder.PayChannel), payChannel)
                                   .Set(nameof(PromotionOrder.PayStatus), payStatus);
                    if(payStatus== PromotionPayState.PaySuccess || payStatus== PromotionPayState.PayFaile)
                    {
                        update = update.Set(nameof(PromotionOrder.PayTime), DateTime.Now);
                    }
                    break;
                case 3://发券
                    update = update.Set(nameof(PromotionOrder.CouponStatus), couponStatus);
                    break;
                case 4://订单状态
                    update = update.Set(nameof(PromotionOrder.OrderStatus), orderStatus);
                    if(orderStatus== PromotionOrderStatus.AuditFaile || orderStatus == PromotionOrderStatus.Expired)
                    {
                        update = update.Set(nameof(PromotionOrder.SignStatus), PromotionSignStatus.SignFaile);
                    }
                    break;
                case 5://报名结果
                    break;
                case 6://发券状态与订单状态
                    update = update.Set(nameof(PromotionOrder.CouponStatus), couponStatus).Set(nameof(PromotionOrder.OrderStatus), orderStatus);
                    if (orderStatus == PromotionOrderStatus.AuditSuccess)
                    {
                        update = update.Set(nameof(PromotionOrder.SignStatus), PromotionSignStatus.SignSuccess);
                    }
                    break;
            }
            var orderEn = await base.GetAsync(id);
            var logEn = GetData(order: orderEn, type: type, bonusStatus: bonusStatus, payCenterOrderID: payCenterOrderID, payChannel: payChannel, payStatus: payStatus, orderStatus: orderStatus);

            bool isSuccess = await base.FindOneAndUpdateAsync(filter: filter, update: update) != null;

            return new Tuple<PromotionOrderLog, bool>(logEn, isSuccess);
        }

        #endregion
        
        #region 实体转换
        /// <summary>
        /// 增加订单日志
        /// </summary>
        /// <param name="order"></param>
        /// <param name="type">修改值(1:积分；2:支付；3:发券；4:订单状态；5:报名结果；</param>
        /// <returns></returns>
        private PromotionOrderLog GetData(PromotionOrder order, int type, PromotionBonusStatus bonusStatus,
            string payCenterOrderID, PayCenter.Enum.PayChannel payChannel, PromotionPayState payStatus, PromotionOrderStatus orderStatus)
        {
            #region 
            var orderLog = new PromotionOrderLog()
            {
                OrderNo = order.OrderNo,
                PayCenterOrderID = order.PayCenterOrderID,
                PromotionID = order.PromotionID,
                PromotionName = order.PromotionName,
                SessionID = order.SessionID,
                PayStateOld = order.PayStatus,
                UserID = order.UserID,
                OrderStatusOld = order.OrderStatus,
                BonusStatusOld = order.BonusStatus,
                CreateTime = DateTime.Now,
            };
            #endregion
            switch (type)
            {
                case 1:
                    orderLog.BonusStatusNew = bonusStatus;
                    orderLog.OperateDesc = string.Format("系统任务-->退积分【{0}】", bonusStatus.Description());
                    break;
                case 2:
                    orderLog.PayStateNew = payStatus;
                    orderLog.PayCenterOrderID = payCenterOrderID;
                    orderLog.OperateDesc = string.Format("系统任务-->退金额【{0}】",  payStatus.Description());
                    break;
                case 3:
                    orderLog.OperateDesc = "发券成功";
                    orderLog.OperateDesc = string.Format("系统任务-->发券成功");
                    break;
                case 4:
                    orderLog.OrderStatusNew = orderStatus;
                    orderLog.OperateDesc = string.Format("系统任务-->操作完成,订单状态更改【{0}】", orderStatus.Description());
                    break;
                case 5:
                    break;
                case 6:
                    orderLog.OrderStatusNew = orderStatus;
                    orderLog.OperateDesc = string.Format("系统任务-->发券成功，订单状态更改为交易成功");
                    break;
            }
            return orderLog;
        }
        #endregion

        #region 活动订单修改
        
        public async Task<Tuple<PromotionOrderLog, bool>> ModifyStatus(long id,int type, PromotionBonusStatus bonusStatus = PromotionBonusStatus.None
            , PromotionOrderStatus orderStatus = PromotionOrderStatus.None, PromotionSignStatus signStatus = PromotionSignStatus.None)
        {
            var order = await base.GetAsync(id);

            var filter = Filter.Eq(nameof(PromotionOrder.ID), id);
            var update = Update.Set(nameof(PromotionOrder.UpdateTime), DateTime.Now);
            var desc = "";
            switch (type)
            {
                case 1: //积分+订单
                    update = update.Set(nameof(PromotionOrder.BonusStatus), bonusStatus).Set(nameof(PromotionOrder.OrderStatus), orderStatus)
                        .Set(nameof(PromotionOrder.SignStatus), signStatus);
                    desc = string.Format("系统任务-->订单:{0},退积分失败,积分状态更改为:{1},订单状态更改为:{2}", order.OrderNo, bonusStatus.Description(), orderStatus.Description());
                    break;
            }

            #region 日志

            var orderLog = new PromotionOrderLog()
            {
                OrderNo = order.OrderNo,
                PayCenterOrderID = order.PayCenterOrderID,
                PromotionID = order.PromotionID,
                PromotionName = order.PromotionName,
                SessionID = order.SessionID,
                PayStateOld = order.PayStatus,
                UserID = order.UserID,
                OrderStatusOld = order.OrderStatus,
                BonusStatusOld = order.BonusStatus,
                CreateTime = DateTime.Now,
                OperateDesc=desc
            };
            #endregion

            bool isSuccess = await base.FindOneAndUpdateAsync(filter: filter, update: update) != null;

            return new Tuple<PromotionOrderLog, bool>(orderLog, isSuccess);
        }

        #endregion

        #region 修改订单状态
        /// <summary>
        /// 修改订单状态
        /// </summary>
        /// <param name="id">订单ID</param>
        /// <param name="couponStatus">发券状态</param>
        /// <param name="orderStatus">订单状态</param>
        /// <returns></returns>
        public async Task<PromotionOrder> ModifyOrderStatus(long id, PromotionCouponStatus couponStatus, PromotionOrderStatus orderStatus)
        {
            var filter = Filter.Eq(nameof(PromotionOrder.ID), id);
            var update = Update.Set(nameof(PromotionOrder.CouponStatus), couponStatus).Set(nameof(PromotionOrder.OrderStatus), orderStatus);
            if (couponStatus == PromotionCouponStatus.SendFaile) {
                update= update.Set(nameof(PromotionOrder.Desc), "因发券失败导致订单失败");
            }
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion

        #region 查询订单
        /// <summary>
        /// 查询订单
        /// </summary>
        /// <param name="promotionIdList">通过活动ID集合</param>
        /// <returns></returns>
        public async Task<List<PromotionOrder>> GetOrderList(List<long> promotionIdList)
        {
            var filter = Filter.In(nameof(PromotionOrder.PromotionID), promotionIdList) &
                Filter.Or(Filter.Eq(nameof(PromotionOrder.OrderStatus), PromotionOrderStatus.Payed),
                Filter.Eq(nameof(PromotionOrder.OrderStatus), PromotionOrderStatus.SubmitSuccess));
            return await base.GetListAsync(filter: filter);
        }
        #endregion

        #region 查询过期数据
        /// <summary>
        /// 查询过期数据
        /// </summary>
        /// <returns></returns>
        public async Task<PromotionOrder> GetExpireOrder()
        {
            //订单状态已支付说明 已经只差发券了 不予过期退
            var filter = Filter.Eq(nameof(PromotionOrder.OrderStatus), PromotionOrderStatus.Unpay) & Filter.Eq(nameof(PromotionOrder.RunStatus), 0)
                & Filter.Lt(nameof(PromotionOrder.ExpireTime), DateTime.Now);
            var sort = Sort.Descending(nameof(PromotionOrder.ID));
            var update = Update.Set(nameof(PromotionOrder.RunStatus),1);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update, sort: sort);
        }

        #endregion

    }
}
