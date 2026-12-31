using Mc.Mall.Service.Core;
using Raven.Rpc.HttpProtocol.Tracing;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Mall.Service.HostCore.Util
{
    public class ServiceConfig
    {
        public static void Init()
        {
            //猫酷卡券API
            var rpcClient_CardVoucherService = new Raven.Rpc.HttpProtocol.RpcHttpClient(Util.WebConfig.SiteDomain_CardVoucherService);
            rpcClient_CardVoucherService.RegistTracing(Util.WebConfig.SystemID, Util.WebConfig.SystemName, Util.WebConfig.EnvironmentType);
            Mc.CardVoucher.Service.Client.APIClient.Init(rpcClient_CardVoucherService);

            //OpService 调用微信
            var rpcClient_OPService = new Raven.Rpc.HttpProtocol.RpcHttpClient(Util.WebConfig.SiteDomain_OPService, timeout: 1000);
            rpcClient_OPService.RegistTracing(Util.WebConfig.SystemID, Util.WebConfig.SystemName, Util.WebConfig.EnvironmentType);
            Mc.OPService.Client.APIClient.Init(rpcClient_OPService);

            //团购
            var tuanClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(Util.WebConfig.SiteDomain_Tuan);
            tuanClient.RegistTracing(Util.WebConfig.SystemID, Util.WebConfig.SystemName, Util.WebConfig.EnvironmentType);
            Mc.Tuan.Service.Client.APIClient.Init(tuanClient);

            //用户中心
            var userClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(Util.WebConfig.SiteDomain_ClientUserService);
            userClient.RegistTracing(Util.WebConfig.SystemID, Util.WebConfig.SystemName, Util.WebConfig.EnvironmentType);
            Mc.ClientUser.Service.Client.APIClient.Init(userClient);

            //支付中心服务
            var pay_service = new Raven.Rpc.HttpProtocol.RpcHttpClient(Util.WebConfig.SiteDomain_Pay);
            pay_service.RegistTracing(Util.WebConfig.SystemID, Util.WebConfig.SystemName, Util.WebConfig.EnvironmentType);
            Mc.PayCenter.Client.PayService.Init(pay_service);

            //初始化消息中心服務端
            var service_MessageCenter = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_MessageCenter);
            service_MessageCenter.RegistTracing(Util.WebConfig.SystemID, Util.WebConfig.SystemName, Util.WebConfig.EnvironmentType);
            Mc.MessageCenter.Client.WechatMessageTemplateService.Init(service_MessageCenter);

            PQRMQClient.GetClient(WebConfig.RabbitMq_Connection_String, PQRMQClient.Name);

            PQRTMQClient.GetClient(WebConfig.RabbitMq_Connection_String, PQRTMQClient.Name);

            Mc.MessageCenter.Client.NewsMessageService.Init(service_MessageCenter);

            //初始化卡券V2服務端
            var service2_CouponService = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_CardVoucherService_v2);
            service2_CouponService.RegistTracing(Util.WebConfig.SystemID, Util.WebConfig.SystemName, Util.WebConfig.EnvironmentType);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(service2_CouponService);

        }
    }
}