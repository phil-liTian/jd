using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;

namespace Mc.PayCenter.IProvider
{
    /// <summary>
    /// 分账相关实现
    /// </summary>
    public interface ISharingProfitProvider
    {
        /// <summary>
        /// 创建分账订单
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<CommonRspResult> CreateSharingProfitOrderInfo(SharingCombineOrderTask task);
        /// <summary>
        /// 执行分账
        /// </summary>
        /// <param name="shareOrder"></param>
        /// <param name="shareFlowId"></param>
        /// <returns></returns>
        Task<bool> OrderSharingProfitExcute(SharingProfitOrderTask task);

        /// <summary>
        /// 查询分账订单任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<bool> OrderSharingQuery(SharingProfitOrderQueryTask task);

        /// <summary>
        /// 执行分账回退
        /// </summary>
        /// <param name="returnOrder"></param>
        /// <returns></returns>
        Task<bool> DoOrderSharingRefund(SharingProfitReturnOrder returnOrder);
        /// <summary>
        /// 创建分账回退订单相关信息
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <returns></returns>
        Task<CommonRspResult> CreateSharingProfitReturnOrderInfo(RefundOrder refundOrder);

        /// <summary>
        /// 查询分账回退结果
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task<bool> OrderSharingReturnQuery(SharingProfitReturnOrder returnOrder);


        #region 完结分账

        /// <summary>
        /// 结束分账
        /// </summary>
        /// <param name="sharingOrder"></param>
        /// <returns></returns>
        Task<bool> FinishOrderSharing(FinishSharingOrderTask sharingOrder);

        /// <summary>
        /// 完结分账接口查询
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<bool> FinishOrderSharingQuery(FinishSharingOrderStatusQueryTask task);

        #endregion

        /// <summary>
        /// 处理分账回退单数据
        /// </summary>
        /// <param name="shareReturnOrder"></param>
        /// <returns></returns>
        Task<bool> ProcessReturnOrderShareData(SharingProfitReturnOrder shareReturnOrder);

        /// <summary>
        /// 激活分账接收方
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<ChannelCommonRspResult> ActiveShareReceiver(Protocol.ActiveShareReceiverRequest request);

        /// <summary>
        /// 添加分账接收方
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<ChannelCommonRspResult> AddSharePayAccount(Protocol.AddShopPayAccountRequest request);
    }
}
