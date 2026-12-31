

using Mc.MPUserIdentity.AuthService.Client;
using Mallcoo.LiteApp.API.Client.Std;

namespace Mc.Park.MP.WebSite
{
    public class ServiceConfig
    {
        public static void Init()
        {
            string userServiceUrl =Mallcoo.AspNetCore.ConfigurationManager.AppSettings["UserCenterService"];
            var rpcClient_UserCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl);
            ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);

            string parkServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ParkServiceUrl"];
            var rpcClient_ParkService = new Raven.Rpc.HttpProtocol.RpcHttpClient(parkServiceUrl);
            Mc.Park.Service.Client.ServiceClient.Init(rpcClient_ParkService);


            string mallServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MallServiceUrl"];
            var rpcClient_MallService = new Raven.Rpc.HttpProtocol.RpcHttpClient(mallServiceUrl);
            Mc.Mall.Client.APIClient.Init(rpcClient_MallService);

            //优惠核心
            string parkDiscountServiceUrl =Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ParkDiscountServiceUrl"];
            var rpcClient_DiscountService = new Raven.Rpc.HttpProtocol.RpcHttpClient(parkDiscountServiceUrl, timeout: 5000);
            Mc.Park.DiscountService.Client.ServiceClient.Init(rpcClient_DiscountService);

            //付费会员
            string vipServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["VipService"];
            var rpcClient_VipService = new Raven.Rpc.HttpProtocol.RpcHttpClient(vipServiceUrl);
            Mc.MemberPro.Service.Client.APIClient.Init(rpcClient_VipService);
            
            //勋章
            string medalServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MedalService"];
            var rpcClient_MedalService = new Raven.Rpc.HttpProtocol.RpcHttpClient(medalServiceUrl);
            Mc.Medal.Service.Client.ServiceClient.Init(rpcClient_MedalService);
            
            //发票中心
            string InvoiceCenterServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["InvoiceCenterService"];
            var rpcClient_InvoiceCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(InvoiceCenterServiceUrl);
            Mc.InvoiceCenter.Client.APIClient.Init(rpcClient_InvoiceCenterService);

            // 券service
            string CouponServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["CouponServiceUrl"];
            var rpcClient_CouponService = new Raven.Rpc.HttpProtocol.RpcHttpClient(CouponServiceUrl);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CouponService);

            //小程序相关
            string rpcLiteClient_Url = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["LiteappUrl:EndPoint"];
            var rpcLiteClient_Service = new Raven.Rpc.HttpProtocol.RpcHttpClient(rpcLiteClient_Url, timeout: 5000);
            LiteAppServiceClient.Init(rpcLiteClient_Service);
            

            //AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_CMSAuthService));
        }

    }
}