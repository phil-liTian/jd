using Mc.CardVoucher.Service.Client;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.HttpProtocol.Tracing;
using Mc.Mall.ClientApp.API.HostCore.Util;
using Mc.MessageCenter.Client;
using System.Net.Http;
using Raven.Rpc.Tracing;

namespace Mc.Mall.ClientApp.API.HostCore.Config
{
    public class ServiceConfig
    {
        public static void Init()
        {
            //初始化配置信息
            WebConfig.Init();

            Action<HttpResponseMessage, RpcContext, TraceLogs> TraceExtensionAct = (response, context, trace) =>
            {
                IEnumerable<string> values = null;
                response.RequestMessage?.Headers?.TryGetValues("RP-time", out values);
                string nginxResTime = values?.FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(nginxResTime))
                {
                    trace.Extensions.Add("NginxResTime", nginxResTime);
                }
            };

            //初始化用户中心服务
            var rpcClient_UserCenterService = new RpcHttpClient(WebConfig.Service_User, timeout: 5000);
            rpcClient_UserCenterService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);

            //初始化OPService的接口服务
            var rpcClient_OPService = new RpcHttpClient(WebConfig.Service_OPService, timeout: 1000);
            rpcClient_OPService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.OPService.Client.APIClient.Init(rpcClient_OPService);

            //初始化卡券系统接口
            var carkVoucherClient = new RpcHttpClient(WebConfig.Service_Coupon, timeout: 3000);
            carkVoucherClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            CardVoucher.Service.Client.APIClient.Init(carkVoucherClient);

            // 注册 2.0发券接口
            var carkVoucherClient_v2 = new RpcHttpClient(WebConfig.Service_Coupon_v2, timeout: 3000);
            carkVoucherClient_v2.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(carkVoucherClient_v2);

            //集团券
            var couponthirdClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Couponthird_Service, timeout: 3000);
            couponthirdClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.CouponThird.API.Client.CouponThirdAPIClient.Init(couponthirdClient);




            //初始化标准版商场基础信息服务
            var mallServiceClient = new RpcHttpClient(WebConfig.Service_Mall, timeout: 3000);
            mallServiceClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Mall.Client.APIClient.Init(mallServiceClient);

            //初始化消息中心服務端
            var msgServiceClient = new RpcHttpClient(WebConfig.Service_MessageCenter, timeout: 3000);
            msgServiceClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            AppPushConsumerService.Init(msgServiceClient);

            //api.mallcoo.cn
            var apiProjectClient = new RpcHttpClient(WebConfig.Api_Project, timeout: 3000);
            apiProjectClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            ApiClient.Init(apiProjectClient);
            //mp.service
            var mpService = new RpcHttpClient(WebConfig.Service_MP, timeout: 3000);
            mpService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            MPServiceAPIClient.Init(mpService);

            //模板消息
            var messageServiceClient = new RpcHttpClient(WebConfig.Service_MessageCenter, timeout: 3000);
            messageServiceClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            TemplateMessageService.Init(messageServiceClient);

            //初始化付费会员服务
            var MemberPlusClient = new RpcHttpClient(WebConfig.Service_MemberPro, timeout: 5000);
            MemberPlusClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.MemberPro.Service.Client.APIClient.Init(MemberPlusClient);

            //初始化抽奖接口客户端
            var lotteryServiceClient = new RpcHttpClient(WebConfig.Service_Lottery,timeout:3000);
            lotteryServiceClient.RegistTracing();
            Mc.Lottery.Service.Client.APIClient.Init(lotteryServiceClient);

            //初始化MallcooPay
            var mallcooPayClient = new RpcHttpClient(WebConfig.MallcooPayUrl, timeout: 3000);
            mallcooPayClient.RegistTracing();
            Mc.MallcooPay.Service.Client.ServiceClient.Init(mallcooPayClient);

            ////初始化用户中心服务
            //var rpcClient_UserCenterService = new RpcHttpClient(WebConfig.Service_User, timeout: 30000);

            //rpcClient_UserCenterService.RegistTracing(Util.WebConfig.SystemID, Util.WebConfig.SystemName, Util.WebConfig.EnvironmentType.ToString());
            //ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);
            ////初始化OPService的接口服务
            //var rpcClient_OPService = new RpcHttpClient(WebConfig.Service_OPService);
            //rpcClient_OPService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            //Mc.OPService.Client.APIClient.Init(rpcClient_OPService);
            ////初始化卡券系统接口
            //var carkVoucherClient = new RpcHttpClient(WebConfig.Service_Coupon);
            //carkVoucherClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            //CardVoucher.Service.Client.APIClient.Init(carkVoucherClient);

            //// 注册 2.0发券接口
            //var carkVoucherClient_v2 = new RpcHttpClient(WebConfig.Service_Coupon_v2); // new RpcHttpClient(WebConfig.ProtocolFormat(WebConfig.SiteDomain_Coupon_Service_v2));
            //Mc.Coupon.API.Client.V1.CouponAPIClient.Init(carkVoucherClient_v2);

            ////初始化标准版商场基础信息服务
            //var mallServiceClient = new RpcHttpClient(WebConfig.Service_Mall);
            //mallServiceClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            //Mc.Mall.Client.APIClient.Init(mallServiceClient);
            ////初始化消息中心服務端
            //var msgServiceClient = new RpcHttpClient(WebConfig.Service_MessageCenter);
            //msgServiceClient.RegistTracing();
            //Mc.MessageCenter.Client.AppPushConsumerService.Init(msgServiceClient);
            ////Mc.MessageCenter.Client.AppPushConsumerService.Init(new RpcHttpClient(WebConfig.Service_MessageCenter));

            ////api.mallcoo.cn
            //var apiProjectClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Api_Project, timeout: 20000);
            //apiProjectClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            //ApiClient.Init(apiProjectClient);

            ////
            //var messageServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_MessageCenter);
            //messageServiceClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            //TemplateMessageService.Init(messageServiceClient);
        }
    }
}
