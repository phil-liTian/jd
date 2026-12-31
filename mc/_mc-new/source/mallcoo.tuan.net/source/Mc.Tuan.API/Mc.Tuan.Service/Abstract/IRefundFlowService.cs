using Mc.Tuan.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Service.Abstract
{
    /// <summary>
    /// 退款状态流转服务
    /// </summary>
    public interface IRefundFlowService
    {
        /// <summary>
        /// 自动退款成功
        /// </summary>
        /// <param name="refundNumber"></param>
        /// <param name="refundTime"></param>
        /// <returns></returns>
        Task<ResponseModel<int>> RefundSuccess(string refundNumber, string refundId, DateTime refundTime);
        /// <summary>
        /// 手动退款成功
        /// </summary>
        /// <param name="refundNumber"></param>
        /// <param name="refundTime"></param>
        /// <param name="manualRefundChannel"></param>
        /// <returns></returns>
        Task<ResponseModel<int>> ManualRefundSuccess(string refundNumber, string refundId, DateTime refundTime, string manualRefundChannel);
        /// <summary>
        /// 转入手动退款
        /// </summary>
        /// <param name="refundNumber"></param>
        /// <param name="reason"></param>
        /// <returns></returns>
        Task<ResponseModel<int>> ManualRefund(string refundNumber, string refundId, string reason);
        /// <summary>
        /// 退款失败
        /// </summary>
        /// <param name="refundNumber"></param>
        /// <param name="failReason"></param>
        /// <returns></returns>
        Task<ResponseModel<int>> RefundFailed(string refundNumber, string refundId, string failReason, long opId, string opName);

        /// <summary>
        /// 退款成功
        /// </summary>
        /// <param name="refundNumber"></param>
        /// <param name="refundTime"></param>
        /// <returns></returns>
        Task<ResponseModel<int>> RefundSuccess2(string refundNumber, string refundId, DateTime refundTime);
        /// <summary>
        /// 退款失败
        /// </summary>
        /// <param name="refundNumber"></param>
        /// <param name="failReason"></param>
        /// <returns></returns>
        Task<ResponseModel<int>> RefundFailed2(string refundNumber, string refundId, string failReason);
    }
}
