using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ReceiveFullGiftService.Configs
{
    public class ServiceConfig
    {
        public static void Init()
        {
            //CustomService
            var rpcClient_CustomService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["CustomConfigService"]);
            Mc.Custom.Client.APIClient.Init(rpcClient_CustomService);

            // 商场服务
            string mallServiceUrl = ConfigurationManager.AppSettings["Service_MallService"];
            Mc.Mall.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(mallServiceUrl));

            //卡券服务
            string cardServiceUrl = ConfigurationManager.AppSettings["CardVoucherService"];
            var rpcClient_CardVoucherService = new Raven.Rpc.HttpProtocol.RpcHttpClient(cardServiceUrl);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CardVoucherService);

            //MySQL初始化
            //Mc.Custom.MySQL.SQLClient.Init(System.Configuration.ConfigurationManager.ConnectionStrings["MySQL_ConnectionString"].ConnectionString);

            //BI接口初始化
            var biApi = ConfigurationManager.AppSettings["BI_API"];
            var biOpenApi = ConfigurationManager.AppSettings["BI_OpenAPI"];
            Mc.Custom.BIAPIClient.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(biApi, timeout: 120000), new Raven.Rpc.HttpProtocol.RpcHttpClient(biOpenApi, timeout: 120000), Config.EnvironmentType);


            var userCenterService = ConfigurationManager.AppSettings["UserCenterService"];
            //消费信息
            Mc.Consume.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(userCenterService));
            //用户中心
            Mc.ClientUser.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(userCenterService));

            //IMSSend
            //IMSSend.Client.ServiceClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Config.IMSSend));
            IMS.Client.ServiceClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Config.IMSSend));
        }
    }
}
