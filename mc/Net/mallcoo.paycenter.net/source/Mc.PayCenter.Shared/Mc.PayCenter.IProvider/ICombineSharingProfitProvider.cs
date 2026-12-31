using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.ProviderEntity;

namespace Mc.PayCenter.IProvider
{
    /// <summary>
    /// 合单分账相关渠道能力
    /// </summary>
    public interface ICombineSharingProfitProvider
    {
        /// <summary>
        /// 创建分账订单
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<CommonRspResult> CreateSharingProfitOrderInfo(SharingCombineOrderTask task);

        /// <summary>
        /// 检查分账订单
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<CommonRspResult> CheckSharingProfitOrderInfo(SharingCombineCheckOrderTask task);

        /// <summary>
        /// 执行合并分账
        /// </summary>
        /// <param name="shareOrder"></param>
        /// <param name="shareFlowId"></param>
        /// <returns></returns>
        Task<bool> CombineOrderSharingProfitExcute(SharingProfitOrderTask task);

        /// <summary>
        /// 查询分账订单任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<bool> CombineOrderSharingQuery(SharingProfitOrderQueryTask task);
       
        /// <summary>
        /// 创建分账回退订单相关信息
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <returns></returns>
        Task<CommonRspResult> CreateCombineSharingReturnOrderInfo(RefundOrder refundOrder);

        /// <summary>
        /// 执行分账回退
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<CommonRspResult> DoOrderCombineSharingRefund(SharingProfitReturnTask task);

        /// <summary>
        /// 结束分账
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<CommonRspResult> FinishCombineOrderSharing(FinishSharingOrderTask task);
    }
}
