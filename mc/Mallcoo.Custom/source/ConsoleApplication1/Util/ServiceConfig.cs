using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole.Util
{
    public class ServiceConfig
    {
        private static string userServiceUrl = ConfigurationManager.AppSettings["UserCenterService"];

        public static void Init()
        {
            var thirdMallcardClient = new Raven.Rpc.HttpProtocol.RpcHttpClient("", timeout: 30000);
            MallCardOutSideHelper.Init(thirdMallcardClient);
            string mallServiceUrl = ConfigurationManager.AppSettings["Service_MallService"];
            Mc.Mall.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(mallServiceUrl));
            //var rpcClient_UserCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl, timeout: 60000);
            //Mc.ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);

            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["CardVoucherService"]));

            Mc.Custom.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["CustomUrl"]));
        }
    }
}
