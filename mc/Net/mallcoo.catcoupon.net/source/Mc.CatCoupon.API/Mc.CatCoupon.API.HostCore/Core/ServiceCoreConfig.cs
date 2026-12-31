using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;

namespace Mc.CatCoupon.API.HostCore.Core
{
    /// <summary>
    /// service 相关配置
    /// </summary>
    public class ServiceCoreConfig
    {
        #region 初始化 接口客户端
        /// <summary>
        /// 初始化 接口客户端
        /// </summary>
        public static void InitShardServiceClient()
        {
            //初始化OPService
            var opRpc = new RpcHttpClient(WebConfig.Service_OPService);
            opRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.OPService.Client.APIClient.Init(opRpc);

            //初始化用户中心Service
            var userRpc = new RpcHttpClient(WebConfig.Service_User);
            userRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.ClientUser.Service.Client.APIClient.Init(userRpc);

            var liteAppRpc = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_LiteAppService);
             liteAppRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mallcoo.LiteApp.API.Client.Std.LiteAppServiceClient.Init(liteAppRpc);

            //初始化券系统接口服务（最新版）
            var rpcClientCoupon2ervice = new RpcHttpClient(WebConfig.Service_Coupon2);
            rpcClientCoupon2ervice.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClientCoupon2ervice);
        }
        #endregion

    } 
}
