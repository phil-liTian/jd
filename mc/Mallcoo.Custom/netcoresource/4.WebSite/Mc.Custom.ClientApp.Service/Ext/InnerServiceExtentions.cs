using Microsoft.Extensions.Configuration;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using System.Configuration;
using System.Text;

namespace Mc.Custom.ClientApp.Service.Ext
{
    public static class InnerServiceExtentions
    {

        public static IConfiguration Configuration { get; set; }
        public static void AddMallcooInnerService(this IServiceCollection services, IConfiguration configuration)
        {
            Configuration = configuration;
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            Mc.ClientUser.Service.Client.APIClient.Init(RegistTracing("McServices:UserCenterService"));
            Mc.Mall.Client.APIClient.Init(RegistTracing("McServices:MallService"));
            Mc.PayCenter.Client.PayService.Init(RegistTracing("McServices:PayCenterService"));
            Mc.MessageCenter2.Client.Std.MessageService.Init(RegistTracing("McServices:MessageCenterService"));
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(RegistTracing("McServices:CouponService"));
            Mc.Consume.Service.Client.APIClient.Init(RegistTracing("McServices:UserCenterService"));
            Mc.OpenPlatform.Service.Client.APIClient.Init(RegistTracing("McServices:OpenService"));
        }

        static RpcHttpClient RegistTracing(string serviceUrlKey)
        {
            
            var rpc =  new Raven.Rpc.HttpProtocol.RpcHttpClient(Configuration[serviceUrlKey]);
            rpc.RegistTracing(Configuration["Tracing:SystemID"], Configuration["Tracing:SystemName"], Configuration["Tracing:Environment"]);
            return rpc;
        }
    }
}