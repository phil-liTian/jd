using System.Threading.Tasks;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Responses;

namespace Mc.PayCenter.IService
{
    /// <summary>
    /// 退款单操作接口
    /// </summary>
    public interface IRefundOrderService
    {
        /// <summary>
        /// 创建退款单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<RefundResponse> RefundCreate(RefundRequest request);
        /// <summary>
        /// 查询退款单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<RefundResponse> RefundQuery(OrderQueryRequest request);
        /// <summary>
        /// 查询退款单信息及日志
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<RefundLogResponse> GetRefundLog(OrderLogRequest request);

        /// <summary>
        /// 待手动退款订单数量查询，提供给mp后台
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<ManualRefundOrderResponse>> GetManualRefundOrder(ManualRefundOrderRequest request);
    }
}
