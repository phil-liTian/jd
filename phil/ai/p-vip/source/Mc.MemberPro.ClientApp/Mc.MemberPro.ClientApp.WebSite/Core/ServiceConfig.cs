using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;

namespace Mc.MemberPro.ClientApp.WebSite.Core
{
    public static class ServiceConfig
    {
        /// <summary>
        /// 接口客户端初始化
        /// </summary>
        public static void ShardServiceClientInit(this IServiceCollection services)
        {
            #region CommonService 服务
            var commonServiceRpc = new RpcHttpClient(WebConfig.Service_Common);
            commonServiceRpc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.Common.Service.Client.CommonServiceClient.Init(commonServiceRpc);
            #endregion

            #region 初始化用户中心服务
            var userServiceRpc = new RpcHttpClient(WebConfig.Service_User);
            userServiceRpc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.ClientUser.Service.Client.APIClient.Init(userServiceRpc);
            #endregion

            #region 支付中心
            var pyCenterRpc = new RpcHttpClient(WebConfig.Service_Pay);
            pyCenterRpc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.PayCenter.Client.PayService.Init(pyCenterRpc);
            #endregion

            #region 付费会员
            var memberProServiceRpc = new RpcHttpClient(WebConfig.Service_VIP);
            memberProServiceRpc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.MemberPro.Service.Client.APIClient.Init(memberProServiceRpc);
            #endregion

            #region mall service
            var mallServiceRpc = new RpcHttpClient(WebConfig.Service_Mall);
            mallServiceRpc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mall.Client.APIClient.Init(mallServiceRpc);
            #endregion

            #region 优惠核心服务
            //资格优惠
            var discountServiceRpc = new RpcHttpClient(WebConfig.DiscountServiceUrl);
            discountServiceRpc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.Park.DiscountService.Client.ServiceClient.Init(discountServiceRpc);

            //优惠核心
            var discountCoreClient = new RpcHttpClient(WebConfig.Park_Discount, timeout: 4000);
            discountCoreClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.Park.DiscountCore.Client.ServiceClient.Init(discountCoreClient);
            #endregion

            #region 券服务

            // 注册 2.0发券接口
            var carkVoucherClient_v2 = new RpcHttpClient(WebConfig.Service_Coupon_v2, timeout: 3000);
            carkVoucherClient_v2.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(carkVoucherClient_v2);

            #endregion

        }
    }
}
