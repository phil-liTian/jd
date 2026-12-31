using Raven.Rpc.HttpProtocol;
using ShoppingMall.CMS.WebSite.App_Start;
using ShoppingMall.CMS.WebSite.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace ShoppingMall.CMS.WebSite
{
    /// <summary>
    ///  全局配置
    /// </summary>
    public class MvcApplication : System.Web.HttpApplication
    {
        /// <summary>
        /// 程序启动
        /// </summary>
        protected void Application_Start()
        {
            ViewEngines.Engines.Clear();
            ViewEngines.Engines.Add(new Engine());
            AreaRegistration.RegisterAllAreas();

            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleTable.EnableOptimizations = WebConfig.IsAssetsCompress;

            Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.Init(new RpcHttpClient(WebConfig.SiteDomain_CMSAuthService));

            Core.APIClient.CMSAPIClient.Init(new RpcHttpClient(WebConfig.SiteDomain_CMSService, timeout: 1000000));
            //Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.Init(new RpcHttpClient(WebConfig.SiteDomain_CMSAuthService));
            if (WebConfig.SiteDomain.Contains("-t"))
            {
                MallCardHelper.MallCardOutSideHelper.Set3rdHttp("http://3rdHttp.service-t.mallcoo.cn/");
            }
            else if (WebConfig.SiteDomain.Contains("-p"))
            {
                MallCardHelper.MallCardOutSideHelper.Set3rdHttp("http://3rdHttp.service-p.mallcoo.cn/");
            }
            else
            {
                MallCardHelper.MallCardOutSideHelper.Set3rdHttp("http://3rdHttp.service.mallcoo.cn/");
            }

            Mc.ClientUser.Service.Client.APIClient.Init(new RpcHttpClient(WebConfig.Service_User));

            Mc.Mall.Client.APIClient.Init(new RpcHttpClient(WebConfig.Service_Mall));

            Mc.MemberPro.Service.Client.APIClient.Init(new RpcHttpClient(WebConfig.Service_Vip));

            //销控
            var pmsClient = new RpcHttpClient(WebConfig.PMS_Service);
            Mallcoo.PMS.Client.APIClient.Init(pmsClient);
        }
    }
}
