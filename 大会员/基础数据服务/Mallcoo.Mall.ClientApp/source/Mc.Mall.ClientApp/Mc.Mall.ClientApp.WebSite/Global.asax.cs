using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;
using System.Web.Http;
using Mc.Mall.ClientApp.WebSite;
using Mc.CardVoucher.Service.Client;
using Raven.Rpc.HttpProtocol;
using Mc.Util;
using Raven.Rpc.Tracing.WebHost;
using System.Web.Http.Dispatcher;
using System.Web.Optimization;
using System.Configuration;
using Mc.Mobile.WebSite.Util;

namespace Mc.Mall.ClientApp.WebSite
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            //注册httpHandler中的路由
            RegisterHandler(RouteTable.Routes);

            #region kafka
            TracingConfig.UseTracingContext(new Raven.Rpc.Tracing.Record.TracingRecordKafka(WebConfig.TracingLogKafkaBroker),
               WebConfig.SystemID,
               WebConfig.SystemName,
               Mc.Mobile.WebSite.Util.BasicWebConfig.EnvironmentType
            );
            #endregion

            #region rabbitmq
            //RabbitMQConfig rabbitMqConfig = new RabbitMQConfig("RabbitMQ_TraceLogs");
            //TracingConfig.UseTracingContext(new Raven.Rpc.Tracing.Record.TracingRecordRabbitmq(
            //    rabbitMqConfig.hostName,
            //    rabbitMqConfig.username,
            //    rabbitMqConfig.password,
            //    new Loger())
            //    ,WebConfig.SystemID
            //    ,WebConfig.SystemName
            //    ,Mc.Mobile.WebSite.Util.BasicWebConfig.EnvironmentType
            //);
            #endregion
            // 在应用程序启动时运行的代码
            AreaRegistration.RegisterAllAreas();

            BundleTable.EnableOptimizations = BasicWebConfig.IsAssetsCompress;
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            ServiceConfig.Init();
        }

        public static void RegisterHandler(RouteCollection routes)
        {
            //配合webconfig中handler，来处理微信的验证请求
            RouteTable.Routes.Add("MP_verify_Handler",
                        new Route("MP_verify_{id}.txt", new Handler.Mp_Verify_Route_Handler()));
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            Exception exception = Server.GetLastError();
            HttpException httpException = exception as HttpException;
            var httpRequestBase = new HttpRequestWrapper(Context.Request);

            if (httpException != null)
            {

            }
            else
            {
#if DEBUG
                //Response.Redirect(SiteCommon.GetCurrentDomain(httpRequestBase) + "error.html?msg=" + exception.Message);
#else
                //Response.Clear();
                //Server.ClearError();
                //Response.TrySkipIisCustomErrors = true;
                //Response.Redirect(SiteCommon.GetCurrentDomain(httpRequestBase) + "error.html?msg=" + exception.Message);
#endif
            }

            //RouteData routeData = new RouteData();
            //routeData.Values.Add("controller", "Error");

            //routeData.Values.Add("action", "Index2");

            //Response.Clear();
            //Server.ClearError();
            //Response.TrySkipIisCustomErrors = true;
            //IController errorController = new Controllers.ErrorController();
            //errorController.Execute(new RequestContext(new HttpContextWrapper(Context), routeData));

            //Response.RedirectToRoute(new { controller = "Error", action = "HttpError404" });
        }

    }

    public class Loger : Mc.Util.Loger, Raven.MessageQueue.ILoger
    { }
}