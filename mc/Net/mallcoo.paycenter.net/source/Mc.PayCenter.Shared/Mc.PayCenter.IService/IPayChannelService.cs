using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Responses;

namespace Mc.PayCenter.IService
{
    /// <summary>
    /// 支付渠道相关service
    /// </summary>
    public interface IPayChannelService
    {
        Task<UrlRouteConfig> GetUrlRouteConfig(int channelId);

        /// <summary>
        /// 获取支付渠道基础配置
        /// </summary>
        /// <param name="channelId"></param>
        /// <returns></returns>
        Task<PayChannelInfo> GetPayChannelInfo(int channelId);

        /// <summary>
        /// 获取支付渠道参数配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<GetChannelConfigResponse> GetChannelParamsConfig(GetChannelConfigRequest request);
        /// <summary>
        /// 查询支持的支付渠道列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<GetPayChannelSupportListResponse>> GetPayChannelSupportList(GetPayChannelSupportListRequest request);
    }
}
