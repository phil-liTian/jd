using Raven.Rpc.Tracing.WebHost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Routing;

namespace Mc.Mall.MP.WebSite
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            System.Diagnostics.Debugger.Break();

            #region kafka
            TracingConfig.UseTracingContext(
            new Raven.Rpc.Tracing.Record.TracingRecordKafka(WebConfig.TracingLogKafkaBroker),
            WebConfig.SystemID,
            WebConfig.SystemName,
            WebConfig.EnvironmentType
            );
            #endregion

            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            ServiceConfig.Init();
            Mallcoo.BzLog.RMQ.RabbitMQClient.Init("RabbitMQ_BzLog");
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            var request = HttpContext.Current.Request;
            var response = HttpContext.Current.Response;
            string origin = request.Headers["Origin"];
            string referer = request.Headers["Referer"];
            if (request.HttpMethod == "OPTIONS" && (!string.IsNullOrEmpty(origin) || !string.IsNullOrEmpty(referer)))
            {
                // 你可以加白名单校验
                if (!string.IsNullOrEmpty(origin))
                {
                    response.AddHeader("Access-Control-Allow-Origin", origin);
                }
                else
                {
                    response.AddHeader("Access-Control-Allow-Origin", referer);
                }
                response.AddHeader("Access-Control-Allow-Credentials", "true");
                response.AddHeader("Access-Control-Allow-Methods", "GET, POST, OPTIONS");
                response.AddHeader("Access-Control-Allow-Headers", "Content-Type,Accept,Cookie,Origin,Referer");

                response.StatusCode = 200;
                response.End();
            }
        }

    }
}
