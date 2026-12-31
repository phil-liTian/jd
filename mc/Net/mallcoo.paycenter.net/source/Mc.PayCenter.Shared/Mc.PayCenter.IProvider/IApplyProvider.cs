using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK;

namespace Mc.PayCenter.IProvider
{
    /// <summary>
    /// 商户进件相关能力
    /// </summary>
    public interface IApplyProvider
    {
        /// <summary>
        /// 查询进件工单
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<QueryApplyMentStateResult> QueryApplyState(long accountId, long mallId, ApplyChannelType channel);

        /// <summary>
        ///查询二级商户号
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<ChannelRspResult> QuerySubMchId(long accountId, long mallId, ApplyChannelType channel);

        /// <summary>
        /// 白条申请签约
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<ChannelRspResult> ApplyWhiteBillSign(long accountId, long mallId, ApplyChannelType channel);

        /// <summary>
        /// 白条查询签约
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<ChannelRspResult> QuerySignInfo(long accountId, long mallId, ApplyChannelType channel);


        /// <summary>
        /// 修改结算信息
        /// </summary>
        /// <param name="x509"></param>
        /// <param name="request"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        Task<ChannelRspResult> ModifySettlement(long accountId, long mallId, ApplyChannelType channel, string body);

        /// <summary>
        /// 查询结算信息
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<ChannelRspResult> QuerySettlementInfo(long accountId, long mallId, ApplyChannelType channel);

        /// <summary>
        /// 附件上传
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
         Task<ChannelRspResult> AttachUpload(long accountId, long mallId, ApplyChannelType channel,string body);
        /// <summary>
        /// 提交报单
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<ChannelRspResult> SubmitApplyMentOrder(long accountId, long mallId, ApplyChannelType channel);
        /// <summary>
        /// 验证打款金额
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        Task<ChannelRspResult> SubmitVerifyAmount(long accountId, long mallId, ApplyChannelType channel, string body);


        /// <summary>
        /// 增开进件
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<ChannelRspResult> SubmitAddtionalApplyMentOrder(long accountId, long mallId, ApplyChannelType channel);

        /// <summary>
        /// 查询增开进件状态
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task QueryAddtionalProductApplyState(long accountId, long mallId, ApplyChannelType channel);
        /// <summary>
        /// 根据产品类型查询二级商户
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="productType"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<ChannelRspResult> QuerySubMchIdByProductType(long accountId, long mallId, string productType, ApplyChannelType channel);

        /// <summary>
        /// 同步增开进件工单
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel">同步渠道</param>
        /// <returns></returns>
        Task<ChannelRspResult> SyncAddtionalOpenOrder(long accountId, ApplyChannelType channel);

        /// <summary>
        /// 添加分账接收方
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="body"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<ChannelRspResult> SubmitAddShareProfitReceiver(long accountId, long mallId, string body, ApplyChannelType channel);

    }
}
