using Raven.Rpc.HttpProtocol.Tracing;

namespace Mc.Promotion.MP.WebSite
{
    public class ServiceConfig
    {
        public static void Init()
        {
           WebConfig.Init();

            MPUserIdentity.AuthService.Client.AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_CMSAuthService));

            // 注册 2.0发券接口
            var carkVoucherClient_v2 = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_CardVoucherService_v2);
            carkVoucherClient_v2.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(carkVoucherClient_v2);

            var userClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_ClientUserService);
            userClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.ClientUser.Service.Client.APIClient.Init(userClient);

            #region 消息中心客户端初始化2.0
            var service_MessageCenter2 = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_MessageCenter2);
            service_MessageCenter2.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.MessageCenter2.Client.Std.MessageService.Init(service_MessageCenter2);
            #endregion

            //付费会员
            var rpcClient_serviceVip = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_VIP);
            rpcClient_serviceVip.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.MemberPro.Service.Client.APIClient.Init(rpcClient_serviceVip);

            //活动报名通知消息队列
            try
            {
                PromotionMQ.Client.RabbitMQClient.Init(WebConfig.RabbitMq_Connection_String);

            }
            catch(Exception ex) { 
            }

            //优惠权益
            var commpageClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.ParkDiscount_Service);
            Mc.Park.DiscountService.Client.ServiceClient.Init(commpageClient);

            //产品销控Service
            var pmsClinet = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.PMS_Service);
            pmsClinet.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mallcoo.PMS.Client.APIClient.Init(pmsClinet);

            // 优惠核心
            var discountCoreClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Park_Discount);
            discountCoreClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.Park.DiscountCore.Client.ServiceClient.Init(discountCoreClient);

            Mallcoo.BzLog.RMQ.RabbitMQClient.Init("RabbitMQ_BzLog");

        }
    }
}
