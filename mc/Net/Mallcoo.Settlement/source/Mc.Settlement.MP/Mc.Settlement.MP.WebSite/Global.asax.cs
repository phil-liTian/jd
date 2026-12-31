using Mc.Settlement.Business;
using Mc.Settlement.MP.WebSite.App_Start;
using Mc.Settlement.Utils;
using Mc.Util;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Raven.Rpc.Tracing.WebHost;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace Mc.Settlement.MP.WebSite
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
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            ServiceConfig.Init();
            //依赖注入
            IServiceCollection services = ServiceCollectionContainer.services;
            var builder = new ConfigurationBuilder()
           .SetBasePath(System.AppDomain.CurrentDomain.BaseDirectory)
           .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            IConfigurationRoot configuration = builder.Build();
            services.Configure<MongoDBSetting>(configuration.GetSection("MongoDBSetting"));
            services.Configure<ONSSetting>(configuration.GetSection("ONSSetting"));

            //mongodb
            var mongodbsetting = services.BuildServiceProvider().GetService<IOptions<MongoDBSetting>>().Value;
            Repository.RepositoryExtension.AddRepositoryOptions(services, mongodbsetting);
            Repository.RepositoryExtension.AddBasicRepositories(services);
            BusinessExtensions.AddService(services);
            ServiceCollectionContainer.services.BuildServiceProvider();
            //Mc.Settlement.CheckTransaction.TransactionExtensions.AddService(services);
        }
    }
    public class Loger : Mc.Util.Loger, Raven.MessageQueue.ILoger
    { }
}
