using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;
using System.Web.Http;
using TemplateParse;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.Tracing.WebHost;
using Mc.MallCardHelper;
using Mc.HF.Staging.Client.Factories;
using ShoppingMall.CMS.Service.HostWeb.Core;

namespace ShoppingMall.CMS.Service.HostWeb
{
    /// <summary>
    /// Global
    /// </summary>
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            //接入Tracing
            TracingConfig.UseTracingContext(
                new Raven.Rpc.Tracing.Record.TracingRecordKafka(Core.WebConfig.TracingLogKafkaBroker),
                Core.WebConfig.SystemID,
                Core.WebConfig.SystemName,
                Core.WebConfig.EnvironmentType.ToString()
            );

            // 在应用程序启动时运行的代码 
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            //RouteConfig.RegisterRoutes(RouteTable.Routes);     

            Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.Init(new RpcHttpClient(ShoppingMall.CMS.Service.HostWeb.Core.WebConfig.SiteDomain_CMSAuthService));
            Mc.ClientUser.Service.Client.APIClient.Init(new RpcHttpClient(ShoppingMall.CMS.Service.HostWeb.Core.WebConfig.Service_User));

            //支付中心
            Mc.PayCenter.Client.PayService.Init(new RpcHttpClient(Core.WebConfig.Service_PayCenter));

            //mall service
            Mc.Mall.Client.APIClient.Init(new RpcHttpClient(Core.WebConfig.Service_Mall));

            //券中心
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Core.WebConfig.Service_Coupon2));

            #region 优惠核心
            Mc.Park.DiscountService.Client.ServiceClient.Init(new RpcHttpClient(Core.WebConfig.PromotionServiceUrl));
            #endregion 

            #region 电商内网shopping.service服务

            ShoppingMall.Service.Client.APIClient.Init(new RpcHttpClient(Core.WebConfig.ShoppingServiceUrl));

            #endregion

            //唯一码服务
            Mc.UniqueCode.Client.UniqueCodeAPIClient.Init(new RpcHttpClient(Core.WebConfig.UniqueCodeService));

            //3rd
            MallCardOutSideHelper.Init(new RpcHttpClient(""));

            //初始化hangfire
            StagingServiceFactory.Init(Core.WebConfig.TSPAppID);


            //销控
            var pmsClient = new RpcHttpClient(Core.WebConfig.PMS_Service);
            Mallcoo.PMS.Client.APIClient.Init(pmsClient);


            //付费会员
            Mc.MemberPro.Service.Client.APIClient.Init(new RpcHttpClient(Core.WebConfig.Service_Vip));

            //liteapp
            var liteappRpcClient = new RpcHttpClient(Core.WebConfig.Service_Liteapp);
            Mallcoo.LiteApp.API.Client.LiteAppServiceClient.Init(liteappRpcClient);

            //新商场服务接口
            Mc.MallService.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.MC_MallService));

        }
    }
}