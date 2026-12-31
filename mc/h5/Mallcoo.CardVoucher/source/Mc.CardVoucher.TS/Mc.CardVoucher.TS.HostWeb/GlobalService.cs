using Mc.CardVoucher.TS.HostWeb.Config;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;

namespace Mc.CardVoucher.TS.HostWeb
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

            #region 初始化[Vcode获取服务]
            var vcodeRpc = new RpcHttpClient(WebConfig.Service_UCode);
            vcodeRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.UniqueCode.Client.UniqueCodeAPIClient.Init(vcodeRpc);
            #endregion


            #region 初始化消息中心服务
            var msgServiceRpc = new RpcHttpClient(WebConfig.Service_MessageCenter);
            msgServiceRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.MessageCenter.Client.Std.TemplateMessageService.Init(msgServiceRpc);
            #endregion

            #region 初始化[团购接口服务]
            var tuanServiceRpc = new RpcHttpClient(WebConfig.Service_Tuan);
            tuanServiceRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Tuan.Service.Client.APIClient.Init(tuanServiceRpc);
            #endregion
        }
    }
}
