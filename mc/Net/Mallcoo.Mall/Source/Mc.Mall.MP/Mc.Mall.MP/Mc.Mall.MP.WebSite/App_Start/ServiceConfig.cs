using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.HttpProtocol.Tracing;
using Mc.Mall.MP.Repository;

namespace Mc.Mall.MP.WebSite
{
    public class ServiceConfig
    {
        public static List<string> cityList = null;
        public static void Init()
        {
            MPUserIdentity.AuthService.Client.AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_CMSAuthService));

            var oPServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_OpService,timeout:90000);//微信图文上传较花时间
            //oPServiceClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            OPServiceClient.Init(oPServiceClient);
            Mc.OPService.Client.APIClient.Init(oPServiceClient);

            var userClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_ClientUserService);
            userClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.ClientUser.Service.Client.APIClient.Init(userClient);

            var cardClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_CardVoucherService);
            cardClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.CardVoucher.Service.Client.APIClient.Init(cardClient);

            // 注册 2.0发券接口
            var carkVoucherClient_v2 = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_CardVoucherService_v2);
            carkVoucherClient_v2.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(carkVoucherClient_v2);

            var tuanClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_Tuan);
            tuanClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.Tuan.Service.Client.APIClient.Init(tuanClient);

            //新版抽奖
            var funClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_FunService);
            funClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mallcoo.Fun.Service.Client.APIClient.Init(funClient);


            //集团券
            var couponthirdClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Couponthird_Service);
            couponthirdClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.CouponThird.API.Client.CouponThirdAPIClient.Init(couponthirdClient);


            #region 消息中心客户端初始化2.0
            var service_MessageCenter2 = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_MessageCenter2);
            service_MessageCenter2.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.MessageCenter2.Client.MessageService.Init(service_MessageCenter2);
            #endregion

            if (!string.IsNullOrWhiteSpace(WebConfig.MerchantTaggingAigcUrl))
            {
                var aigcClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.MerchantTaggingAigcUrl, timeout: 35000);
                aigcClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
                AiTag.MerchantTaggingClient.Init(aigcClient);
            }

            if (!string.IsNullOrWhiteSpace(WebConfig.TagImportServiceUrl))
            {
                var tagImportHttpClient = new System.Net.Http.HttpClient
                {
                    BaseAddress = new System.Uri(WebConfig.TagImportServiceUrl.TrimEnd('/') + "/"),
                    Timeout = System.TimeSpan.FromSeconds(35)
                };
                TagImport.TagImportClient.Init(tagImportHttpClient);
            }

            //mallservice
            var mallServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_MallService);
            mallServiceClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.Mall.Client.APIClient.Init(mallServiceClient);

            //服务市场
            var rpcClient_serviceMarket = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_ServiceMarket);
            rpcClient_serviceMarket.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.AppStore.Client.APIClient.Init(rpcClient_serviceMarket);

            //付费会员
            var rpcClient_serviceVip = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_VIP);
            rpcClient_serviceVip.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.MemberPro.Service.Client.APIClient.Init(rpcClient_serviceVip);

            //新美大
            var meituanClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_MeiTuanService);
            meituanClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.MeiTuan.APIClient.Init(meituanClient);

            //初始化城市数据
            cityList =new MallRepo().GetListCity();

            // 定制站点
            var customClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_CustomService);
            customClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.Custom.Client.APIClient.Init(customClient);

            var rpcClient_CateringClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_Catering_API);
            rpcClient_CateringClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.Catering.Client.APIClient.Init(rpcClient_CateringClient);

            //小程序
            var liteapp_Service = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Liteapp_Service);
            liteapp_Service.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mallcoo.LiteApp.API.Client.LiteAppServiceClient.Init(liteapp_Service);

            //淘宝service
            var taobaoProxyServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_TaobaoProxyService);
            taobaoProxyServiceClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.TaobaoProxy.Client.APIClient.Init(taobaoProxyServiceClient);

            //支付中心服务
            var pay_service = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_Pay);
            pay_service.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.PayCenter.Client.PayService.Init(pay_service);

            //礼品兑换api
            var gift_Api = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Gift_Api);
            gift_Api.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.Gift.Client.APIClient.Init(gift_Api);

            //活动报名通知消息队列
            PromotionMQ.Client.RabbitMQClient.Init(WebConfig.RabbitMq_Connection_String);

            // 电商Service
            var shoppingMallClient= new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.ShoppingMall_Service);
            //shoppingMallClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            ShoppingMall.Service.Client.APIClient.Init(shoppingMallClient);
            
            // 电商Service
            var brandClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Brand_Service);
            brandClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Brand.Client.APIClient.Init(brandClient);

            //优惠权益
            var commpageClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.ParkDiscount_Service);
            commpageClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.Park.DiscountService.Client.ServiceClient.Init(commpageClient);

            //产品销控Service
            var pmsClinet = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.PMS_Service);
            pmsClinet.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mallcoo.PMS.Client.APIClient.Init(pmsClinet);

            // 优惠核心
            var discountCoreClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Park_Discount);
            discountCoreClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.Park.DiscountCore.Client.ServiceClient.Init(discountCoreClient);

        }
    }
}
