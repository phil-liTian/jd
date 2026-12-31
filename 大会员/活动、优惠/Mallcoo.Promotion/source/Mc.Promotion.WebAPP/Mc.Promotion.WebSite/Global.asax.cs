using Mc.Mobile.WebSite.Util;
using Mc.Promotion.WebSite.App_Start;
using Mc.Util;
using Raven.Rpc.Tracing.WebHost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace Mc.Promotion.WebSite
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            RabbitMQConfig rabbitMqConfig = new RabbitMQConfig("RabbitMQ_TraceLogs");
            TracingConfig.UseTracingContext(new Raven.Rpc.Tracing.Record.TracingRecordRabbitmq(
                rabbitMqConfig.hostName,
                rabbitMqConfig.username,
                rabbitMqConfig.password,
                new Loger())
            );

            // 在应用程序启动时运行的代码
            AreaRegistration.RegisterAllAreas();

            BundleTable.EnableOptimizations = BasicWebConfig.IsAssetsCompress;
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            ServiceConfig.Init();
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            Exception exception = Server.GetLastError();
            HttpException httpException = exception as HttpException;

            if (httpException != null)
            {

            }
            else
            {
#if DEBUG
#else
                Response.Clear();
                Server.ClearError();
                Response.TrySkipIisCustomErrors = true;
                Response.Redirect("/error.html?msg=" + exception.Message);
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
