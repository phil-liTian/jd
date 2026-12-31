using Raven.Rpc.HttpProtocol.Tracing;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ConsumeCoupon.Service.Util
{
    public class ServiceConfig
    {
        public static void Init()
        {
            //CustomService
            var rpcClient_CustomService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["CustomConfigService"]);
            Client.APIClient.Init(rpcClient_CustomService);

            string userCenterServiceUrl = ConfigurationManager.AppSettings["UserCenterService"];
            var rpcClient_ConsumeService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userCenterServiceUrl, timeout: 60000);
            Mc.Consume.Service.Client.APIClient.Init(rpcClient_ConsumeService);

            string cardVoucherServiceUrl = ConfigurationManager.AppSettings["CardVoucherService"];
            var rpcClient_cardVoucherService = new Raven.Rpc.HttpProtocol.RpcHttpClient(cardVoucherServiceUrl, timeout: 60000);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_cardVoucherService);

            Mc.IMS.Client.ServiceClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["IMSSend"]));
            Mc.IMSSend.Client.ServiceClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["IMSSend"]));
        }
    }
}
