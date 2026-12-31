using Mc.CardVoucher.Export.HostWeb.Config;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;

namespace Mc.CardVoucher.Export.HostWeb
{
    public class GlobalService
    {
        /// <summary>
        /// 接口客户端初始化
        /// </summary>
        public static void InterfaceClientInit()
        {
            #region 初始化券中心service
            var couponRpc = new RpcHttpClient(WebConfig.Service_Coupon2, timeout: 40000);
            couponRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(couponRpc);
            #endregion

            #region 后台登录及权限认证初始化
            var mpAuthRpc = new RpcHttpClient(WebConfig.Service_MPAuth);
            mpAuthRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            MPUserIdentity.AuthService.Client.AuthAPIClient.Init(mpAuthRpc);
            #endregion
        }
    }
}
