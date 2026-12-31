using Mc.Mall.Enum;
using Mc.Tuan.Entity;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Tuan.API.ContractModel;
using Mc.Tuan.API.ContractModel.Refund;
using Mc.Tuan.Enum;

namespace Mc.Tuan.Service.Abstract
{
    /// <summary>
    /// 订单退款服务
    /// </summary>
    public interface IOrderRefundService
    {
        /// <summary>
        /// 查询退款单
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<RefundOrder> GetRefundOrderAsync(string id);
        /// <summary>
        /// 查询退款单
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        RefundOrder GetRefundOrder(string id);
        /// <summary>
        /// 申请退款订单详情
        /// </summary>
        /// <returns></returns>
        Task<ResponseModel<RefundOrder, int>> ApplyRefundOrderItemAsync(long mallId, long userId, string orderId, int refundNum, string refundReason, OrderRefundStatus status = OrderRefundStatus.RefundApplying);
        /// <summary>
        /// 撤销退款订单详情
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="orderItemId"></param>
        /// <returns></returns>
        Task<Raven.Rpc.IContractModel.ResponseModel<int>> CancelRefundOrderItemAsync(long mallId, long userId, string orderItemId);
        /// <summary>
        /// 内部系统退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="refundReason"></param>
        /// <returns></returns>
        ResponseModel<RefundOrder, int> ApplySystemRefundOrder(Order order, string refundReason, int? payChannel);
        /// <summary>
        /// 支付中心系统退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="refundReason"></param>
        /// <param name="payChannel"></param>
        /// <returns></returns>
        Task<ResponseModel<RefundOrder, int>> SyncPayCenterRefundOrderAsync(Order order, string refundReason, int payChannel, string refundNumber);
        ///// <summary>
        ///// 卡券是否可退
        ///// </summary>
        ///// <param name="mallId"></param>
        ///// <param name="userId"></param>
        ///// <param name="orderItemId"></param>
        ///// <returns></returns>
        //Task<ResponseModel<int>> CanReturnCouponAsync(long mallId, long userId, string orderItemId);
        /// <summary>
        /// 重置退款申请
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="orderId"></param>
        /// <param name="orderItemId"></param>
        /// <returns></returns>
        Task<Raven.Rpc.IContractModel.ResponseModel<int>> ResetApply(long mallId, long userId, string orderId, string refundOrderId);

        Task<ResponseModel> CouponExpiredNotify(string bussinessId, long couponId, DateTime expiredTime);

        //Task<bool> FreezeCoupon(string refundOrderId);

        //Task<bool> UnFreezeCoupon(string refundOrderId);

        Task<AuditingOrderCountModel> GetAdudingOrderCount(long mallId);

        List<RefundOrderItem> GetRefundOrderItemListByRefundOrderId(string refundOrderId);
        /// <summary>
        /// 根据订单号获取退款单
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        Task<List<RefundOrder>> GetRefundOrderByMallIdOrderId(string orderId, long mallId);
    }
}
