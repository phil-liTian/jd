using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;

namespace Mc.CardVoucher.Service.HostCore.Core
{
    /// <summary>
    /// 程序启动 配置
    /// </summary>
    public class StartupConfig
    {
        #region 初始化接口客户端
        /// <summary>
        /// 初始化接口客户端
        /// </summary>
        public static void InitShardServiceClient()
        {
            #region 初始化用户中心接口
            var userRpc = new RpcHttpClient(WebConfig.Service_User);
            userRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.ClientUser.Service.Client.APIClient.Init(userRpc);
            #endregion

            //初始化UniqueCode服务
            Mc.UniqueCode.Client.UniqueCodeAPIClient.Init(new RpcHttpClient(WebConfig.Service_UCode));

            //初始化卡券V2接口
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(new RpcHttpClient(WebConfig.Service_Coupon2, timeout: 30000));
            //初始化OPService
            var opRpc = new RpcHttpClient(WebConfig.Service_OPService);
            opRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.OPService.Client.APIClient.Init(opRpc);
        }
        #endregion
    }
}
