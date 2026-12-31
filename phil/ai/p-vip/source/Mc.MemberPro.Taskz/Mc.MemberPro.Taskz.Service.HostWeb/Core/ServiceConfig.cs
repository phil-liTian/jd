using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;

namespace Mc.MemberPro.Taskz.Service.HostWeb.Core
{
    public static class ServiceConfig
    {
        /// <summary>
        /// 初始化接口客户端
        /// </summary>
        public static void ShardServiceClientInit(this IServiceCollection services)
        {
            //付费会员接口服务
            var memberproRpcHttpClient = new RpcHttpClient(ConfigHelper.Service_VIP);
            memberproRpcHttpClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.MemberPro.Service.Client.APIClient.Init(memberproRpcHttpClient);

            //初始化消息中心接口服务
            var messageRpcHttpClient = new RpcHttpClient(ConfigHelper.Service_MessageCenter);
            messageRpcHttpClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.MessageCenter.Client.Std.TemplateMessageService.Init(messageRpcHttpClient);

            //初始化消息中心2.0接口服务
            var message2RpcHttpClient = new RpcHttpClient(ConfigHelper.Service_MessageCenter2);
            message2RpcHttpClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.MessageCenter2.Client.Std.MessageService.Init(message2RpcHttpClient);

            //初始化唯一码生成
            var uniqueCodeRpcHttpClient = new RpcHttpClient(ConfigHelper.Service_UCode, timeout: 30 * 60 * 1000);
            uniqueCodeRpcHttpClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.UniqueCode.Client.UniqueCodeAPIClient.Init(uniqueCodeRpcHttpClient);

            //初始化券中心服务
            var couponRpcHttpClient = new RpcHttpClient(ConfigHelper.Service_Coupon);
            couponRpcHttpClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(couponRpcHttpClient);

            //初始化用户中心服务
            var userRpcHttpClient = new RpcHttpClient(ConfigHelper.Service_User);
            userRpcHttpClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.ClientUser.Service.Client.APIClient.Init(userRpcHttpClient);

            //初始化支付中心服务
            var payCenterHttpClient = new RpcHttpClient(ConfigHelper.Service_PayCenter);
            payCenterHttpClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.PayCenter.Client.PayService.Init(payCenterHttpClient);

            //优惠核心
            var discountCoreClient = new RpcHttpClient(ConfigHelper.Park_Discount, timeout: 4000);
            discountCoreClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.Park.DiscountCore.Client.ServiceClient.Init(discountCoreClient);

            //初始化消息队列
            MQClient.GetClient(ConfigHelper.RabbitMq_Connection_String, MQClient.Name);
        }
    }
}
