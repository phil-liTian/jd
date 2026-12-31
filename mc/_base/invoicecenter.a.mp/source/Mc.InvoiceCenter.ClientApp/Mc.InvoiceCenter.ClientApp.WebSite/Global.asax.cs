using Mc.Util;
using Raven.Rpc.Tracing.WebHost;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace Mc.InvoiceCenter.ClientApp.WebSite
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            //RabbitMQConfig rabbitMqConfig = new RabbitMQConfig("RabbitMQ_TraceLogs");
            //TracingConfig.UseTracingContext(new Raven.Rpc.Tracing.Record.TracingRecordRabbitmq(
            //    rabbitMqConfig.hostName,
            //    rabbitMqConfig.username,
            //    rabbitMqConfig.password,
            //    new Loger())
            //);

            ServiceConfig.Init();

            AreaRegistration.RegisterAllAreas();
            BundleTable.EnableOptimizations = WebConfig.IsAssetsCompress;
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
        }
    }
    public class Loger : Mc.Util.Loger, Raven.Rpc.Tracing.Record.RabbitMQ.ILoger
    { }
}
