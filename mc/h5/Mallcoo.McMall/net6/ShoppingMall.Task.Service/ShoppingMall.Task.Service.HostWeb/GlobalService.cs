using Mallcoo.Extensions;
using Mc.HF.Staging.Client.Factories;
using ShoppingMall.Task.OrderService.Core;
using ShoppingMall.Task.OrderService;

namespace ShoppingMall.Task.Service.HostWeb
{
    public static class GlobalService
    {
        public static IServiceCollection InitGlobalService(this IServiceCollection services)
        {
            MQClient.GetClient(WebConfig.RabbitMq_Connection_String, MQClient.Name);

            //初始化用户中心客户端
            Mc.ClientUser.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_User));

            //mall service
            Mc.Mall.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_Mall));

            //初始化消费积分客户端
            Mc.Consume.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_User));

            //卡券客户端初始化
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_Coupon2));

            //优惠核心服务初始化
            Mc.Park.DiscountService.Client.ServiceClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.PromotionServiceUrl));

            #region 支付中心
            Mc.PayCenter.Client.PayService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_PayCenter));
            #endregion

            #region shoppingmall.service

            ShoppingMall.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.ShoppingMallService, timeout: 1000 * 90));
            #endregion

            #region 消息中心接口服务
            Mc.MessageCenter.Client.Std.TemplateMessageService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_MessageCenter));

            #endregion


            Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_CMSAuthService));

            #region 分销佣金服务

            Mallcoo.Transfer.Service.Client.TransferAsyncClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_Transfer));
            #endregion

            NLogFactory.Init();

            #region 3rd
            Mc.MallCardHelper.MallCardOutSideHelper.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(""));
            #endregion

            //消息中心2.0 订阅消息
            Mc.MessageCenter2.Client.Std.MessageService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_Message2));

            //金币乐园
            Mc.GoldParadise.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.GoldPark_Service));



            //开票中心
            Mc.InvoiceCenter.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_Invoice));

            //告警中心
            //AlarmCenterServiceFactory.Init();

            //初始化hangfire
            //StagingServiceFactory.Init(WebConfig.TSPAppID);

            //新商场服务接口
            Mc.MallService.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.MC_MallService));

            return services;
        }
    }
}
