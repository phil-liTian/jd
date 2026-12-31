using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol.Responses;

namespace Mc.PayCenter.IService
{
    /// <summary>
    /// 支付账户服务
    /// </summary>
    public interface IPayAccountService
    {

        #region 支付账户逻辑变更，原有方法注释 201701/23 明浩
        ///// <summary>
        ///// 支付宝支付账户
        ///// </summary>
        ///// <param name="mallId">商场ID</param>
        ///// <param name="appId">应用系统ID</param>
        ///// <param name="channel">支付渠道</param>
        ///// <param name="version">支付账号版本号</param>
        ///// <returns></returns>
        //Task<AliPayAccount> GetAliPayAccount(long mallId, int appId,PayChannel channel,int version=-1);

        ///// <summary>
        ///// 微信支付账户
        ///// </summary>
        ///// <param name="mallId">商场ID</param>
        ///// <param name="appId">应用系统ID</param>
        ///// <param name="channel">支付渠道</param>
        ///// <param name="version">支付账号版本号</param>
        ///// <returns></returns>
        //Task<WxPayAccount> GetWxPayAccount(long mallId, int appId, int channel, int version = -1);

        ///// <summary>
        ///// 支付宝退款或查询账号
        ///// 所有退款，查询都使用开放平台账号
        ///// </summary>
        ///// <param name="mallId">商场ID</param>
        ///// <param name="appId">应用系统ID</param>
        ///// <param name="version">支付账号版本号</param>
        ///// <returns></returns>
        //Task<AliPayAccount> GetAliRefundAccount(long mallId, int appId, int version = -1);
        #endregion

        ///// <summary>
        ///// 商场应用支付账号配置支持的支付渠道
        ///// </summary>
        ///// <param name="mallId"></param>
        ///// <param name="appid"></param>
        ///// <returns></returns>
        //Task<List<PayChannel>> GetAllowChannels(long mallId, int appid);
        /// <summary>
        /// 根据路由规则，生成账户ID
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="appid"></param>
        /// <param name="routeParams"></param>
        /// <returns></returns>
        Task<string> GetAccountId(long mallId, int appid, Dictionary<string, string> routeParams);
        ///// <summary>
        ///// 获取支付宝支付账户
        ///// </summary>
        ///// <param name="accountId">账户ID</param>
        ///// <param name="channel">支付渠道</param>
        ///// <returns></returns>
        //Task<AliPayAccount> GetAliPayAccount(string accountId, int channel);
        ///// <summary>
        ///// 获取支付宝退款账户，因为支付退款只能使用开放平台账号，所以不需要知道支付渠道
        ///// </summary>
        ///// <param name="accountId">支付账户ID</param>
        ///// <param name="version">支付账户版本号</param>
        ///// <returns></returns>
        //Task<AliPayAccount> GetAliRefundAccount(string accountId, int version);
        ///// <summary>
        ///// 获取微信支付账户
        ///// </summary>
        ///// <param name="accountId">账户ID</param>
        ///// <param name="channel">支付渠道</param>
        ///// <returns></returns>
        //Task<WxPayAccount> GetWxPayAccount(string accountId, int channel);
        ///// <summary>
        ///// 获取微信退款账户，也可用于回调时按版本号及渠道来获取支付账户
        ///// </summary>
        ///// <param name="accountId">支付账户ID</param>
        ///// <param name="version">支付账户版本号</param>
        ///// <param name="channel">支付渠道</param>
        ///// <returns></returns>
        //Task<WxPayAccount> GetWxRefundAccount(string accountId, int version, int channel);
        ///// <summary>
        ///// 获取支付宝支付账号，按版本号（用于支付回调）
        ///// </summary>
        ///// <param name="accountId">支付账户ID</param>
        ///// <param name="version">支付账户版本号</param>
        ///// <param name="channel">支付渠道</param>
        ///// <returns></returns>
        //Task<AliPayAccount> GetAliPayAccountByVersion(string accountId, int version, int channel);
        ///// <summary>
        ///// 根据支付单号获取支持的支付方式
        ///// </summary>
        ///// <returns></returns>
        //Task<List<PayChannel>> GetAllowChannelsByOrderNo(string orderNo);

        //Task<List<ChannelInfo>> GetAllowChannelsByOrderNo(string orderNo, DataSource source);
        Task<List<ChannelInfo>> GetAllowChannelsByOrderNo(PaymentOrder order, PayOrderExtend orderExtend, int source, bool aliNewApp, bool forAllInSharingAppId = false);
        //Task<UnionPayAccount> GetUnionPayAccount(string accountId);
        //Task<UnionPayAccount> GetUnionPayAccountByVersion(string accountId, int version);
        //Task<PaPayAccount> GetPaPayAccount(string accountId);
        //Task<PaPayAccount> GetPaPayAccountByVersion(string accountId, int version);

        /// <summary>
        /// 支持的支付渠道名称
        /// </summary>
        /// <param name="combineOrder"></param>
        /// <param name="orderExtends"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        Task<List<SupportPayChannel>> GetSupportChannelsByCombineOrderNo(CombinePaymentOrder combineOrder, List<PayOrderExtend> orderExtends, int source);

        /// <summary>
        /// 支持的支付渠道名称Ext（Ext在原有逻辑基础上，增加了通联支付分账的处理）
        /// </summary>
        Task<List<SupportPayChannel>> GetSupportChannelsByCombineOrderNoExt(CombinePaymentOrder combineOrder, List<PayOrderExtend> orderExtends, int source);

        Task<List<ChannelInfo>> GetAllowChannelsByCombineOrderNo(CombinePaymentOrder combineOrder, List<PayOrderExtend> orderExtends, int source);
        Task<TAccount> GetPayAccount<TAccount>(string accountId, int channel, string appId = "") where TAccount : BasePayAccount;

        Task<Entity.PayAccountConfig.PayAccountConfig> GetPayAccount(string accountId);

        Task<TAccount> GetPayAccountByVersion<TAccount>(string accountId, int channel, int version, string appId = "")
            where TAccount : BasePayAccount;

        Task<TAccount> GetRefundAccount<TAccount>(string accountId, int channel, int version, string appId = "")
            where TAccount : BasePayAccount;

        //Task<string> GetChannelDisplayName(string accountId, int channel);
        Task<string> GetChannelDisplayName(long mallId, int channel);

        Task<TAccount> GetCurrentRefundAccount<TAccount>(string accountId, int channel, string appId = "")
            where TAccount : BasePayAccount;

        /// <summary>
        /// 获取路由支付配置
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="appId"></param>
        /// <param name="routeParams"></param>
        /// <returns></returns>
        Task<GetAccountRouteConfigResponse> GetAccountRouteConfig(string accountId, long mallId, int appId, Dictionary<string, string> routeParams);
    }
}
