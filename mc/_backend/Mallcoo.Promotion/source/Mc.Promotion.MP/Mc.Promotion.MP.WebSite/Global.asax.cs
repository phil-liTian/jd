using Mc.MPUserIdentity.AuthService.Client;
using Mc.Promotion.MP.WebSite.Core;
using Mc.Util;
using Raven.Rpc.Tracing.WebHost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Routing;

namespace Mc.Promotion.MP.WebSite
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            // 在应用程序启动时运行的代码
            //AreaRegistration.RegisterAllAreas();
            //GlobalConfiguration.Configure(WebApiConfig.Register);
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            RabbitMQConfig rabbitMQConfig = new RabbitMQConfig("RabbitMQ_TraceLogs");
            TracingConfig.UseTracingContext(new Raven.Rpc.Tracing.Record.TracingRecordRabbitmq(
                rabbitMQConfig.hostName,
                rabbitMQConfig.username,
                rabbitMQConfig.password,
                new Loger())
            );

            //初始化配置文件
            WebConfig.Init();

            //授权登陆初始化
            AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_MPAuth));
        }
    }
    public class Loger : Raven.MessageQueue.ILoger
    {
        public void LogError(Exception ex, object dataObj)
        {

        }
    }
}
