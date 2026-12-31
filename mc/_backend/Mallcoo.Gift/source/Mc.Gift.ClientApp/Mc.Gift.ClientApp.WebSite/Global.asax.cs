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

namespace Mc.Gift.ClientApp.WebSite
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            TracingConfig.UseTracingContext(
                new Raven.Rpc.Tracing.Record.TracingRecordKafka(ConfigurationManager.AppSettings["TracingLogKafkaBroker"]),
                WebConfig.SystemID,
                WebConfig.SystemName,
                Mc.Mobile.WebSite.Util.BasicWebConfig.EnvironmentType
            );

            ServiceConfig.Init();

            // 在应用程序启动时运行的代码
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            BundleTable.EnableOptimizations = WebConfig.IsAssetsCompress;

            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
        }
    }


    public class Loger : Mc.Util.Loger, Raven.MessageQueue.ILoger
    { }
}
