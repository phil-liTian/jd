using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.HttpProtocol.Tracing;

namespace Mc.Park.DiscountService.HostCore.Config
{
    public class ServiceConfig
    {
        public static void Init()
        {
            int timeout = 3000;

            //UserCenterService
            //string userServiceUrl = ConfigurationManager.AppSettings["UserCenterService"];
            ////string cardServiceUrl = ConfigurationManager.AppSettings["CardVoucherService"];
            //var rpcClient_UserCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl, timeout: timeout);
            //rpcClient_UserCenterService.OnRequest += RpcClient_UserCenterService_OnRequest;
            //rpcClient_UserCenterService.OnResponse += RpcClient_UserCenterService_OnResponse;
            //rpcClient_UserCenterService.OnError += RpcClient_UserCenterService_OnError;
            //rpcClient_UserCenterService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);

            //ClientUser.Service.StandardClient.APIClient.Init(rpcClient_UserCenterService);

            //用户中心初始化(简略版)
            string UserUrl_small = System.Configuration.ConfigurationManager.AppSettings["mallcoo_user_small"];
            var rpcClient_user_small = new Raven.Rpc.HttpProtocol.RpcHttpClient(UserUrl_small, timeout: timeout);
            rpcClient_user_small.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.ClientUser.Service.StandardClient.APIClient.Init(rpcClient_user_small);

            string VipServiceUrl = ConfigurationManager.AppSettings["VipService"];
            var rpcClient_VipService = new Raven.Rpc.HttpProtocol.RpcHttpClient(VipServiceUrl, timeout: timeout);
            rpcClient_VipService.OnRequest += RpcClient_UserCenterService_OnRequest;
            rpcClient_VipService.OnResponse += RpcClient_UserCenterService_OnResponse;
            rpcClient_VipService.OnError += RpcClient_UserCenterService_OnError;
            rpcClient_VipService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.MemberPro.Service.Client.APIClient.Init(rpcClient_VipService);

            string apiServiceUrl = ConfigurationManager.AppSettings["ApiSiteUrl"];
            var rpcClient_ApiService = new Raven.Rpc.HttpProtocol.RpcHttpClient(apiServiceUrl, timeout: timeout);
            rpcClient_ApiService.OnRequest += RpcClient_UserCenterService_OnRequest;
            rpcClient_ApiService.OnResponse += RpcClient_UserCenterService_OnResponse;
            rpcClient_ApiService.OnError += RpcClient_UserCenterService_OnError;
            Service.McApi.Init(rpcClient_ApiService);

            string cardVoucherService2Url = ConfigurationManager.AppSettings["CardVoucherService2"];
            var rpcClient_CardVoucherService2 = new Raven.Rpc.HttpProtocol.RpcHttpClient(cardVoucherService2Url, timeout: timeout);
            rpcClient_CardVoucherService2.OnRequest += RpcClient_UserCenterService_OnRequest;
            rpcClient_CardVoucherService2.OnResponse += RpcClient_UserCenterService_OnResponse;
            rpcClient_CardVoucherService2.OnError += RpcClient_UserCenterService_OnError;
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CardVoucherService2);

            //MallCardHelper
            var ThirdServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient("");
            Mc.MallCardHelper.MallCardOutSideHelper.Init(ThirdServiceClient);
            //Service.ServiceConfig.Init();

            //勋章
            string medalServiceUrl = ConfigurationManager.AppSettings["MedalService"];
            var rpcClient_MedalService = new Raven.Rpc.HttpProtocol.RpcHttpClient(medalServiceUrl, timeout: timeout);
            rpcClient_MedalService.OnRequest += RpcClient_UserCenterService_OnRequest;
            rpcClient_MedalService.OnResponse += RpcClient_UserCenterService_OnResponse;
            rpcClient_MedalService.OnError += RpcClient_UserCenterService_OnError;
            Mc.Medal.Service.Client.ServiceClient.Init(rpcClient_MedalService);

            //BI用户标签
            string biServiceUrl = ConfigurationManager.AppSettings["BIService"];
            var rpcClient_biService = new Raven.Rpc.HttpProtocol.RpcHttpClient(biServiceUrl, timeout: timeout);
            rpcClient_biService.OnRequest += RpcClient_UserCenterService_OnRequest;
            rpcClient_biService.OnResponse += RpcClient_UserCenterService_OnResponse;
            rpcClient_biService.OnError += RpcClient_UserCenterService_OnError;
            rpcClient_biService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.BIPark.Service.Client.ServiceClient.Init(rpcClient_biService);
        }

        private static void RpcClient_UserCenterService_OnError(Exception ex, System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private static void RpcClient_UserCenterService_OnResponse(System.Net.Http.HttpResponseMessage response, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private static void RpcClient_UserCenterService_OnRequest(System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }
    }
}
