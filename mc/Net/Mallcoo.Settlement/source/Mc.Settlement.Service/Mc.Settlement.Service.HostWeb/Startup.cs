using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Settlement.Business;
using Mc.Settlement.MQ;
using Mc.Settlement.Service.MQSubscribe;
//using Mc.Settlement.Service.ONSConsume;
using Mc.Settlement.Utils;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Serialization;
using Raven.CacheClient;
using Raven.Rpc.Tracing.WebHost;

namespace Mc.Settlement.Service.HostWeb
{
    public static class Startup
    {
        //public IConfiguration configuration { get; }
        //public Startup(IConfiguration configuration)
        //{
        //    this.configuration = configuration;
        //}
        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public static void ConfigureServices(this IServiceCollection services, IConfiguration configuration)
        {
            //配置
            services.Configure<RabbitMqSetting>(configuration.GetSection("RabbitMqSetting"));
            services.Configure<MongoDBSetting>(configuration.GetSection("MongoDBSetting"));
            services.Configure<ONSSetting>(configuration.GetSection("ONSSetting"));
            services.Configure<ClientConfiguration>(configuration.GetSection("RedisSetting"));

            //mongodb
            var mongodbsetting = services.BuildServiceProvider().GetService<IOptions<MongoDBSetting>>().Value;
            Repository.RepositoryExtension.AddRepositoryOptions(services, mongodbsetting);
            Repository.RepositoryExtension.AddBasicRepositories(services);
            //rabbitmq
            Mc.Settlement.MQ.MQExtensions.AddService(services);
            //ons
            //service
            //Mc.Settlement.CheckTransaction.TransactionExtensions.AddService(services);
            BusinessExtensions.AddService(services);

            //cache
            Mc.Settlement.Cache.CacheExtensions.AddService(services);

            Mc.Settlement.Service.ServiceExtensions.AddService(services);
            //services.AddHostedService<LifetimeEventsHostedService>();
            //tracing
            //TracingConfig.UseTracingContext(
            //   new Raven.Rpc.Tracing.Record.TracingRecordKafka(configuration.GetSection("TracingLogKafkaBroker").Value),
            //  "settlement_service",
            //  "清结算中心",
            //  configuration.GetSection("Environment").Value
            //);

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        //public void Configure(IApplicationBuilder app, IHostingEnvironment env, ILoggerFactory loggerFactory)
        //{
        //    //loggerFactory.AddNlog();
        //    NLog.LogManager.LoadConfiguration("SettlementNlog.config");
        //    if (env.IsDevelopment())
        //    {
        //        app.UseDeveloperExceptionPage();
        //    }
        //    app.UseMvc();
        //    //app.Run(async (context) =>
        //    //{
        //    //    await context.Response.WriteAsync("Hello World!");
        //    //});
        //}

    }
}
