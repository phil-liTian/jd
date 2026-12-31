using Mc.Util;
using Raven.Rpc.Tracing.WebHost;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace Mc.Invite.ClientApp.WebSite
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            //TracingLogKafkaBroker
            TracingConfig.UseTracingContext(
                new Raven.Rpc.Tracing.Record.TracingRecordKafka(ConfigurationManager.AppSettings["TracingLogKafkaBroker"]),
                WebConfig.SystemID,
                WebConfig.SystemName,
                Mc.Mobile.WebSite.Util.BasicWebConfig.EnvironmentType
            );

            ServiceConfig.Init();

            // 在应用程序启动时运行的代码
            AreaRegistration.RegisterAllAreas();

            BundleTable.EnableOptimizations = WebConfig.IsAssetsCompress;
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            Exception ex = Server.GetLastError();
            if (WebConfig.Environment == "2" && ex is HttpException)
                Response.Redirect("//m.mallcoo.cn/a/home/error.html?msg=" + HttpUtility.UrlEncode("Code:" + ((HttpException)ex).GetHttpCode()));
        }
    }
}
