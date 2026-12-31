using Mc.PayCenter.Protocol;
using System.Threading.Tasks;

namespace Mc.PayCenter.Client
{
    /// <summary>
    /// 渠道相关
    /// </summary>
    public partial class PayService
    {

        /// <summary>
        /// 异步查询支持的支付渠道列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<GetPayChannelSupportListResponse>> GetPayChannelSupportListAsync(GetPayChannelSupportListRequest request)
        {
            return await _client.PostAsync<GetPayChannelSupportListRequest, PayResponse<GetPayChannelSupportListResponse>>(Resource.PayChannelSupportListAsync, request);
        }

        /// <summary>
        /// 查询支持的支付渠道列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<GetPayChannelSupportListResponse> GetPayChannelSupportList(GetPayChannelSupportListRequest request)
        {
            return _client.Post<GetPayChannelSupportListRequest, PayResponse<GetPayChannelSupportListResponse>>(Resource.PayChannelSupportListAsync, request);
        }
    }
}
