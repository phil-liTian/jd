using Mc.CardVoucher.TS.MpSend.HostWeb.Config;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;

namespace Mc.CardVoucher.TS.MpSend.HostWeb
{
    public class GlobalService
    {
        public static void Init()
        {
            #region 初始化用户中心Service
            var userRpc = new RpcHttpClient(WebConfig.Service_User);
            userRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.ClientUser.Service.Client.APIClient.Init(userRpc);
            #endregion

            #region 初始化券中心service
            var couponRpc = new RpcHttpClient(WebConfig.Service_Coupon);
            couponRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(couponRpc);
            #endregion

            //初始化BI 数据服务
            //Mallcoo.BI.API.Client.APIClient.Init(new RpcHttpClient(WebConfig.Service_eyes + "api/", timeout: 60000));
        }
    }
}
