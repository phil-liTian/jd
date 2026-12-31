using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Repository
{
    /// <summary>
    /// 退单
    /// </summary>
    public class PromotionRefundOrderRepo : MallSPBaseRepository_Mongo<PromotionRefundOrder, long>
    {
        #region 修改退单状态以及返回退单日志
        /// <summary>
        /// 修改退单状态以及返回退单日志
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <param name="modifyType">修改类型1:金额；2:积分；3:退单状态；</param>
        /// <param name="updatorID">修改人ID</param>
        /// <param name="updator">修改人</param>
        /// <param name="payCenterRefundOrderID">支付中心退单号</param>
        /// <param name="refundStatus">退款状态</param>
        /// <param name="bonusStatus">退积分状态</param>
        /// <param name="refundOrderStatus">退单状态</param>
        /// <returns></returns>
        public async Task<Tuple<PromotionRefundOrderLog, bool>> ModifyRefundOrder(long orderId, int modifyType, long updatorID, string updator, string payCenterRefundOrderID = "",
            PromotionPayState refundStatus = PromotionPayState.None, PromotionBonusStatus bonusStatus = PromotionBonusStatus.None,
            PromotionRefundOrderStatus refundOrderStatus = PromotionRefundOrderStatus.None)
        {
            PromotionRefundOrderLog orderLog = new PromotionRefundOrderLog();
            var filter = Filter.Eq(nameof(PromotionRefundOrder.OrderID), orderId);
            var update = Update.Set(nameof(PromotionRefundOrder.UpdateTime), DateTime.Now).Set(nameof(PromotionRefundOrder.Updator), updator)
                .Set(nameof(PromotionRefundOrder.UpdatorID), updatorID);
            string refundDesc = string.Empty;

            var refundOrder = await base.GetAsync(filter: filter);

            switch (modifyType)
            {
                case 1:
                    //金额
                    var nowTime = DateTime.Now;
                    update = update.Set(nameof(PromotionRefundOrder.PayCenterRefundOrderID), payCenterRefundOrderID)
                        .Set(nameof(PromotionRefundOrder.RefundStatus), refundOrderStatus).Set(nameof(PromotionRefundOrder.RefundTime), nowTime);
                    orderLog.PayCenterRefundOrderID = payCenterRefundOrderID;
                    orderLog.RefundOrderStatusNew = refundOrderStatus;
                    refundDesc = string.Format("退款服务-->支付中心退单号{0},已支付订单退款", payCenterRefundOrderID);
                    break;
                case 2:
                    //积分
                    update = update.Set(nameof(PromotionRefundOrder.BonusStatus), bonusStatus);
                    orderLog.BonusStatusNew = bonusStatus;
                    refundDesc = string.Format("退积分服务-->退积分结果{0}", bonusStatus.Description());
                    break;
                case 3:
                    //订单状态
                    update = update.Set(nameof(PromotionRefundOrder.RefundOrderStatus), refundOrderStatus);
                    orderLog.RefundOrderStatusNew = refundOrderStatus;
                    if(refundOrderStatus == PromotionRefundOrderStatus.RefundSuccess)
                    {
                        update = update.Set(x => x.RefundComplateTime, DateTime.Now);
                    }
                    refundDesc = string.Format("系统任务-->状态更改结果{0}", refundOrderStatus.Description());
                    break;
            }
            //获取退单日志
            var refundOrderLog = ExchangeOrderLog(refundOrder: refundOrder, orderLog: orderLog, refundDesc: refundDesc);
            bool isSuccess = await base.FindOneAndUpdateAsync(filter: filter, update: update) != null;
            return new Tuple<PromotionRefundOrderLog, bool>(refundOrderLog, isSuccess);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="refundOrder">退单</param>
        /// <param name="orderLog">退单日志</param>
        /// <param name="refundDesc">描述</param>
        /// <returns></returns>
        private PromotionRefundOrderLog ExchangeOrderLog(PromotionRefundOrder refundOrder, PromotionRefundOrderLog orderLog, string refundDesc)
        {
            if (refundOrder != null)
            {
                orderLog.RefundOrderID = refundOrder.ID;
                orderLog.MallID = refundOrder.MallID;
                orderLog.RefundOrderNo = refundOrder.RefundOrderNo;
                orderLog.PromotionID = refundOrder.PromotionID;
                orderLog.PromotionName = refundOrder.PromotionName;
                orderLog.SessionID = refundOrder.SessionID;
                orderLog.UserID = refundOrder.UserID;
                orderLog.RefundOrderStatusOld = refundOrder.RefundOrderStatus;
                orderLog.RefundStatusOld = refundOrder.RefundStatus;
                orderLog.BonusStatusOld = refundOrder.BonusStatus;
                orderLog.OperateDesc = refundDesc;
            }
            return orderLog;
        }

        #endregion


        public async Task<Tuple<PromotionRefundOrderLog, bool>> ModifyRefundOrderField(long orderId,int modifyType,PromotionBonusStatus bonusStatus = PromotionBonusStatus.None,
            PromotionRefundOrderStatus refundOrderStatus = PromotionRefundOrderStatus.None)
        {
            string refundDesc = string.Empty;
            PromotionRefundOrderLog orderLog = new PromotionRefundOrderLog();
            var filter = Filter.Eq(nameof(PromotionRefundOrder.OrderID), orderId);
            var update = Update.Set(nameof(PromotionRefundOrder.UpdateTime), DateTime.Now).Set(nameof(PromotionRefundOrder.Updator), "系统任务");
            switch (modifyType)
            {
                case 1://修改积分状态与订单状态
                    update = update.Set(nameof(PromotionRefundOrder.BonusStatus), bonusStatus).Set(nameof(PromotionRefundOrder.RefundOrderStatus),refundOrderStatus);
                    orderLog.RefundOrderStatusNew = refundOrderStatus;
                    orderLog.BonusStatusNew = bonusStatus;
                    refundDesc = string.Format("系统任务-->退积分结果{0},订单状态:{1}",bonusStatus.Description(),refundOrderStatus.Description());
                    break;
            }
            var refundOrder = await base.GetAsync(filter: filter);
            var refundOrderLog = ExchangeOrderLog(refundOrder: refundOrder, orderLog: orderLog, refundDesc: refundDesc);
            bool isSuccess = await base.FindOneAndUpdateAsync(filter: filter, update: update) != null;
            return new Tuple<PromotionRefundOrderLog, bool>(refundOrderLog, isSuccess);
        }

        #region 自动审核通过 -- 待审核改为待退款
        /// <summary>
        /// 审核通过 -- 待审核改为待退款
        /// </summary>
        /// <param name="refundId">退单ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<PromotionRefundOrder> AuditSuccess()
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.RefundOrderStatus, PromotionRefundOrderStatus.RefundAudit),
                                Filter.Lt(x => x.AutoRefundTime, DateTime.Now)
                ) ;
            var update = Update.Set(x => x.RefundOrderStatus, PromotionRefundOrderStatus.RefundAuditing)
                               .Set(x => x.RefundAuditPassTime, DateTime.Now);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 查询退款单是否存在
        public async Task<PromotionRefundOrder> ModifyRefundOrder(PromotionRefundOrder entity)
        {
            var filter = Filter.Eq(x => x.OrderID, entity.OrderID);
            var update = Update.Set(x => x.MallID, entity.MallID)
                               .Set(x => x.OrderID, entity.OrderID)
                               .Set(x => x.OrderNo, entity.OrderNo)
                               //.Set(x => x.RefundOrderNo,entity.RefundOrderNo)
                               .Set(x => x.IsRefundStock, entity.IsRefundStock)
                               .Set(x => x.PayCenterRefundOrderID, entity.PayCenterRefundOrderID)
                               .Set(x => x.PromotionID, entity.PromotionID)
                               .Set(x => x.PromotionName, entity.PromotionName)
                               .Set(x => x.SessionID, entity.SessionID)
                               .Set(x => x.UserID, entity.UserID)
                               .Set(x => x.UserName, entity.UserName)
                               .Set(x => x.Mobile, entity.Mobile)
                               .Set(x => x.Bonus, entity.Bonus)
                               .Set(x => x.Amount, entity.Amount)
                               .Set(x => x.PayType, entity.PayType)
                               .Set(x => x.Reason, entity.Reason)
                               .Set(x => x.AutoRefundTime, entity.AutoRefundTime)
                               .Set(x => x.RefundOrderStatus, entity.RefundOrderStatus);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }


        #endregion


        #region 修改退单描述
        /// <summary>
        /// 修改退单描述
        /// </summary>
        /// <param name="orderID">订单ID</param>
        /// <param name="desc">描述</param>
        /// <returns></returns>
        public async Task ModifyRefundDesc(long orderID, string desc)
        {
            var filter = Filter.Eq(x => x.OrderID, orderID);
            var update = Update.Set(x => x.Desc, desc);
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        /// <summary>
        /// 改为可以重试
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public async Task ModifyRepeat(long orderID)
        {
            var filter = Filter.Eq(x => x.OrderID, orderID);
            var update = Update.Set(x => x.IsRepeat, true);
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion


        #region 修改退单状态以及返回退单日志
        /// <summary>
        /// 修改退单状态以及返回退单日志
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <param name="modifyType">修改类型1:金额；2:积分；3:退单状态；</param>
        /// <param name="updatorID">修改人ID</param>
        /// <param name="updator">修改人</param>
        /// <param name="payCenterRefundOrderID">支付中心退单号</param>
        /// <param name="refundStatus">退款状态</param>
        /// <param name="bonusStatus">退积分状态</param>
        /// <param name="refundOrderStatus">退单状态</param>
        /// <returns></returns>
        public async Task<Tuple<PromotionRefundOrderLog, bool>> ModifyRefundOrderByPay(long orderId, int modifyType, long updatorID, string updator, string payCenterRefundOrderID = "",
            PromotionPayState refundStatus = PromotionPayState.None, PromotionBonusStatus bonusStatus = PromotionBonusStatus.None,
            PromotionRefundOrderStatus refundOrderStatus = PromotionRefundOrderStatus.None, DateTime? refundTime = null)
        {
            PromotionRefundOrderLog orderLog = new PromotionRefundOrderLog();
            var filter = Filter.Eq(nameof(PromotionRefundOrder.OrderID), orderId);
            var update = Update.Set(nameof(PromotionRefundOrder.UpdateTime), DateTime.Now).Set(nameof(PromotionRefundOrder.Updator), updator)
                .Set(nameof(PromotionRefundOrder.UpdatorID), updatorID);
            string refundDesc = string.Empty;
            switch (modifyType)
            {
                case 1:
                    //金额
                    var nowTime = DateTime.Now;
                    update = update.Set(nameof(PromotionRefundOrder.PayCenterRefundOrderID), payCenterRefundOrderID)
                        .Set(nameof(PromotionRefundOrder.RefundStatus), refundStatus).Set(nameof(PromotionRefundOrder.RefundTime), refundTime.Value);
                    if (refundStatus == PromotionPayState.RefundFaile)
                    {
                        update = update.Set(nameof(PromotionRefundOrder.RefundOrderStatus), refundOrderStatus);
                        orderLog.RefundOrderStatusNew = refundOrderStatus;
                    }
                    orderLog.PayCenterRefundOrderID = payCenterRefundOrderID;
                    orderLog.RefundStatusNew = refundStatus;
                    refundDesc = string.Format("系统任务-->退单编号:RefundOrderID,支付中心退单号{0},退款结果:{1},退款时间{2}", payCenterRefundOrderID, refundStatus.Description(), refundTime.Value);
                    break;
                case 2:
                    //积分
                    update = update.Set(nameof(PromotionRefundOrder.BonusStatus), bonusStatus);
                    orderLog.BonusStatusNew = bonusStatus;
                    refundDesc = string.Format("系统任务-->退单编号:RefundOrderID,退积分状态:{0}", bonusStatus.Description());
                    break;
                case 3:
                    //订单状态
                    update = update.Set(nameof(PromotionRefundOrder.RefundOrderStatus), refundOrderStatus);
                    orderLog.RefundOrderStatusNew = refundOrderStatus;
                    refundDesc = string.Format("系统任务-->退单编号:RefundOrderID,退单状态修改为{0}", refundOrderStatus.Description());
                    break;
            }
            //获取退单日志
            var refundOrderLog = await ExchangeOrderLog(orderId: orderId, orderLog: orderLog, refundDesc: refundDesc);
            bool isSuccess = await base.FindOneAndUpdateAsync(filter: filter, update: update) != null;
            return new Tuple<PromotionRefundOrderLog, bool>(refundOrderLog, isSuccess);
        }


        private async Task<PromotionRefundOrderLog> ExchangeOrderLog(long orderId, PromotionRefundOrderLog orderLog, string refundDesc)
        {
            var filter = Filter.Eq(nameof(PromotionRefundOrder.OrderID), orderId);
            var refundOrder = await base.GetAsync(filter: filter);
            if (refundOrder != null)
            {
                orderLog.RefundOrderID = refundOrder.ID;
                orderLog.MallID = refundOrder.MallID;
                orderLog.RefundOrderNo = refundOrder.RefundOrderNo;
                orderLog.PromotionID = refundOrder.PromotionID;
                orderLog.PromotionName = refundOrder.PromotionName;
                orderLog.SessionID = refundOrder.SessionID;
                orderLog.UserID = refundOrder.UserID;
                orderLog.RefundOrderStatusOld = refundOrder.RefundOrderStatus;
                orderLog.RefundStatusOld = refundOrder.RefundStatus;
                orderLog.BonusStatusOld = refundOrder.BonusStatus;
                orderLog.OperateDesc = refundDesc.Replace("RefundOrderID", refundOrder.RefundOrderNo);
            }
            return orderLog;
        }

        #endregion

    }
}
