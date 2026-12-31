using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.PayAccount;
using System.Threading.Tasks;

namespace Mc.PayCenter.Client
{
    /// <summary>
    /// 支付账号相关
    /// </summary>
    public partial class PayService
    {
        #region 支付宝获取userid

        /// <summary>
        /// 获取授权地址
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<GetDefaultAliPayAuthResponse>> GetDefaultAliPayAuthAsync(GetDefaultAliPayAuthRequest request)
        {
            return await _client.PostAsync<GetDefaultAliPayAuthRequest, PayResponse<GetDefaultAliPayAuthResponse>>(Resource.GetDefaultAliPayAuth, request);
        }

        /// <summary>
        /// 获取支付宝用户ID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<string>> GetDefaultAliOpenIdAsync(AliUidRequest request)
        {
            return await _client.PostAsync<AliUidRequest, PayResponse<string>>(Resource.GetDefaultAliOpenId, request);
        }

        #endregion


        #region 根据shopIds获取商户支付账号

        /// <summary>
        /// 异步根据shopIds获取商户支付账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<PayPlatformShopPayAccountQueryResult>> GetShopPayAccountsByShopIdsAsync(PayPlatformShopPayAccountQueryRequest request)
        {
            return await _client.PostAsync<PayPlatformShopPayAccountQueryRequest, PayResponse<PayPlatformShopPayAccountQueryResult>>(Resource.GetShopPayAccountsByShopIds, request);
        }

        /// <summary>
        /// 根据shopIds获取商户支付账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<PayPlatformShopPayAccountQueryResult>> GetShopPayAccountsByShopIds(PayPlatformShopPayAccountQueryRequest request)
        {
            return await _client.PostAsync<PayPlatformShopPayAccountQueryRequest, PayResponse<PayPlatformShopPayAccountQueryResult>>(Resource.GetShopPayAccountsByShopIds, request);
        }
        #endregion



        #region 获取平台商场收款账号

        /// 异步获取平台商场收款账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<PlatformMallPayAccountResult>> GetPlatformMallPayAccountsAsync(PlatformMallPayAccountRequest request)
        {
            return await _client.PostAsync<PlatformMallPayAccountRequest, PayResponse<PlatformMallPayAccountResult>>(Resource.GetPlatformMallPayAccounts, request);
        }

        /// <summary>
        /// 同步获取平台商场收款账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<PlatformMallPayAccountResult>> GetPlatformMallPayAccounts(PlatformMallPayAccountRequest request)
        {
            return await _client.PostAsync<PlatformMallPayAccountRequest, PayResponse<PlatformMallPayAccountResult>>(Resource.GetPlatformMallPayAccounts, request);
        }
        #endregion


        #region 获取商场平台支付渠道

        /// <summary>
        /// 异步获取商场平台支付渠道
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<MallPlatformPayChannelResult>> GetMallPlatformPayChannelAsync(MallPlatformPayChannelRequest request)
        {
            return await _client.PostAsync<MallPlatformPayChannelRequest, PayResponse<MallPlatformPayChannelResult>>(Resource.GetMallPlatformPayChannel, request);
        }

        /// <summary>
        /// 获取商场平台支付渠道
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<MallPlatformPayChannelResult>> GetMallPlatformPayChannel(MallPlatformPayChannelRequest request)
        {
            return await _client.PostAsync<MallPlatformPayChannelRequest, PayResponse<MallPlatformPayChannelResult>>(Resource.GetMallPlatformPayChannel, request);
        }
        #endregion


        #region 获取分账支付账号

        /// <summary>
        /// 异步获取分账支付账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<GetSharePayAccountResponse>> GetSharePayAccountAsync(GetSharePayAccountRequest request)
        {
            return await _client.PostAsync<GetSharePayAccountRequest, PayResponse<GetSharePayAccountResponse>>(Resource.GetSharePayAccountUrl, request);
        }

        /// <summary>
        /// 获取分账支付账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<GetSharePayAccountResponse>> GetSharePayAccount(GetSharePayAccountRequest request)
        {
            return await _client.PostAsync<GetSharePayAccountRequest, PayResponse<GetSharePayAccountResponse>>(Resource.GetSharePayAccountUrl, request);
        }
        #endregion
    }
}
