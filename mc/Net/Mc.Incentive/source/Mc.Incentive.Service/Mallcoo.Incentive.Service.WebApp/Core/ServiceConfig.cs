using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;

namespace Mc.Incentive.Service.HostCore.Core
{
    /// <summary>
    /// Service 相关配置
    /// </summary>
    public class ServiceConfig
    {
        public static void InitShardServiceClient()
        {
            #region 用户中心
            var userRpc = new RpcHttpClient(WebConfig.Service_User);
            userRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.ClientUser.Service.Client.APIClient.Init(userRpc);
            #endregion

            #region 消费单
            var consumeRpc = new RpcHttpClient(WebConfig.Service_User);
            consumeRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Consume.Service.Client.APIClient.Init(consumeRpc);
            #endregion

            #region 初始化抽奖ServiceV2
            var lotteryV2RPCClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_LotteryV2);
            lotteryV2RPCClient.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mallcoo.Fun.Service.Client.APIClient.Init(lotteryV2RPCClient);
            #endregion

            #region 初始化新卡券接口服务
            var cardVoucherRPCClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_Coupon2);
            cardVoucherRPCClient.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(cardVoucherRPCClient);
            #endregion

            #region 初始化CommonService
            var commonServiceRPCClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_Common);
            commonServiceRPCClient.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Common.Service.Client.CommonServiceClient.Init(commonServiceRPCClient);
            #endregion
        }
    }
}
