using Mc.Promotion.WebAPP.API.HostCore.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.WebAPP.API.HostCore.Config
{
    public class ServiceConfig
    {
        public static void Init()
        {
            // Mc.Config.Service.Client.ConfigAPIClient.FileAddress = AppDomain.CurrentDomain.BaseDirectory + "config.json";
            //初始化配置信息
            WebConfig.Init();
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
            //carkVoucherClient.RegistTracing();
            //CardVoucher.Service.Client.APIClient.Init(carkVoucherClient);
            ////初始化标准版商场基础信息服务
            //var mallServiceClient = new RpcHttpClient(WebConfig.Service_Mall);
            //mallServiceClient.RegistTracing();
            //Mc.Mall.Client.APIClient.Init(mallServiceClient);
            ////初始化消息中心服務端
            //Mc.MessageCenter.Client.AppPushConsumerService.Init(new RpcHttpClient(WebConfig.Service_MessageCenter));
            ////
            //var apiProjectClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Api_Project);
            //apiProjectClient.RegistTracing();
            //ApiClient.Init(apiProjectClient);

            ////
            //var messageServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_MessageCenter);
            ////messageServiceClient.RegistTracing();
            //TemplateMessageService.Init(messageServiceClient);
        }
    }
}
