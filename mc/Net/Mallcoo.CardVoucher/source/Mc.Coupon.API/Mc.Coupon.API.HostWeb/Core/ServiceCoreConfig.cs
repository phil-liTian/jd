using Mallcoo.Framework.Apollo;
using Mc.Coupon.API.Service.Core;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;

namespace Mc.Coupon.API.HostCore.Core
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
            //[Vcode获取服务]
            var uCodeRpc = new RpcHttpClient(WebConfig.Service_UCode);
            uCodeRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.UniqueCode.Client.UniqueCodeAPIClient.Init(uCodeRpc);

            //初始化OPService
            var opRpc = new RpcHttpClient(WebConfig.Service_OPService);
            opRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.OPService.Client.APIClient.Init(opRpc);

            //初始化用户中心Service
            var userRpc = new RpcHttpClient(WebConfig.Service_User);
            userRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.ClientUser.Service.Client.APIClient.Init(userRpc);

            //初始化商场相关Service
            var mallRpc = new RpcHttpClient(WebConfig.Service_Mall);
            mallRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Mall.Client.APIClient.Init(mallRpc);
        }
        #endregion
    }
}
