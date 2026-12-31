using Microsoft.Extensions.Configuration;
using System.Text;

namespace Mc.Invite.ClientApp.API.Ext
{
    public static class InnerServiceExtentions
    {
        public static void AddMallcooInnerService(this IServiceCollection services, IConfiguration configuration)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            Mc.ClientUser.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(configuration["McServices:UserCenterService"]));
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(configuration["McServices:CardVoucherService"]));
            Mc.Incentive.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(configuration["McServices:IncentiveUrl"]));
            Tuan.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(configuration["McServices:TuanUrl"]));
            Mc.Lottery.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(configuration["McServices:LotteryServiceUrl"]));
            Mallcoo.Fun.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(configuration["McServices:FunService"]));
            Mc.MessageCenter2.Client.Std.MessageService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(configuration["McServices:MessageCenterService"]));
            AllAPIClient.EnterpriseAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(configuration["McServices:Enterprise_Service"]));
        }
    }
}