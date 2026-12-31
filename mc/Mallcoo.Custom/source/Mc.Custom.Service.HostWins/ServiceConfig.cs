using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Service.HostWins
{
    public class ServiceConfig
    {
        public static void Init()
        {
            MallCardHelper.MallCardOutSideHelper.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient("",timeout:50000));

            // 用户中心
            var userServiceUrl = ConfigurationManager.AppSettings["UserCenterService"];
            var rpcClient_UserCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl, timeout: 60000);
            Mc.ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);


            // 商场服务
            string mallServiceUrl = ConfigurationManager.AppSettings["Service_MallService"];
            Mc.Mall.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(mallServiceUrl));


            // 游戏
            string lotteryServiceUrl = ConfigurationManager.AppSettings["LotteryServiceUrl"];
            var lotteryServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(lotteryServiceUrl);
            Mc.Lottery.Service.Client.APIClient.Init(lotteryServiceClient);

            // 券
            string cardServiceUrl = ConfigurationManager.AppSettings["CardVoucherService"];
            var rpcClient_CouponService = new Raven.Rpc.HttpProtocol.RpcHttpClient(cardServiceUrl);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CouponService);

            // 消费积分
            var rpcClient_ConsumService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl, timeout: 60000);
            Mc.Consume.Service.Client.APIClient.Init(rpcClient_ConsumService);

            //支付中心
            string payCenterUrl = ConfigurationManager.AppSettings["PayCenterUrl"];
            var rpcClient_PayCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(payCenterUrl);
            //rpcClient_PayCenterService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.PayCenter.Client.PayService.Init(rpcClient_PayCenterService);

            // 消息中心
            var _messageCenterServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(System.Configuration.ConfigurationManager.AppSettings["MessageCenterService"]);
            Mc.MessageCenter.Client.TemplateMessageService.Init(_messageCenterServiceClient);

            // 定制站点
            Mc.Custom.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(System.Configuration.ConfigurationManager.AppSettings["CustomConfigService"]));

            // 内容管理
            Mc.Content.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(System.Configuration.ConfigurationManager.AppSettings["ContentConfigService"]));

            //BI
            var biApi = ConfigurationManager.AppSettings["BI_API"];
            Mc.Custom.BIAPIClient.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(biApi, timeout: 120000), System.Configuration.ConfigurationManager.AppSettings["EnvironmentType"]);
        }
    }
}
