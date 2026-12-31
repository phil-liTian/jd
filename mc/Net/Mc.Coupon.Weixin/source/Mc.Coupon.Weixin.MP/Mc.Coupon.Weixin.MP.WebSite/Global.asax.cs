using Mc.Coupon.Weixin.MP.WebSite.Util;
using Raven.Rpc.Tracing.WebHost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace Mc.Coupon.Weixin.MP.WebSite
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            TracingConfig.UseTracingContext(
                 new Raven.Rpc.Tracing.Record.TracingRecordKafka(WebConfig.TracingLogKafkaBroker),
                 WebConfig.SystemID,
                 WebConfig.SystemName,
                 WebConfig.EnvironmentType.ToString()
             );

            ServiceConfig.Init();
        }
    }
}
