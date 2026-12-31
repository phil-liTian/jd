using System;
using System.Threading.Tasks;
using Microsoft.Owin;
using Owin;
using System.Web.Http;
using Mc.Promotion.Service.HostCore.App_Start;
using Mc.Util;
using Raven.Rpc.Tracing.Owin;
using Raven.Rpc.HttpProtocol;
using Mc.Promotion.Service.HostCore.Core;

//[assembly: OwinStartup(typeof(Mc.Promotion.Service.HostCore.Startup))]

namespace Mc.Promotion.Service.HostCore
{
    public class Startup
    {
        public void Configuration(IAppBuilder appBuilder)
        {
            var config = new HttpConfiguration();

            WebApiConfig.Register(config);
            FilterConfig.RegisterGlobalFilters(config.Filters);

            RabbitMQConfig rabbitMQConfig = new RabbitMQConfig("RabbitMQ_TraceLogs");
            appBuilder.UseTracingContext(new Raven.Rpc.Tracing.Record.TracingRecordRabbitmq(
                rabbitMQConfig.hostName,
                rabbitMQConfig.username,
                rabbitMQConfig.password,
                new LocalLoger())
            );
            //初始化配置信息
            WebConfig.Init();

            //加载WebApi中间件
            appBuilder.UseWebApi(config);
        }
    }

    public class LocalLoger : Raven.MessageQueue.ILoger
    {
        public void LogError(Exception ex, object dataObj)
        {

        }
    }
}
