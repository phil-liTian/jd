using Mc.Settlement.Business;
using Mc.Settlement.MQ;
using Mc.Settlement.Service.MQSubscribe;
//using Mc.Settlement.Service.ONSConsume;
using Mc.Settlement.Utils;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Topshelf;
using NLog;
using NLog.Extensions.Logging;
using Raven.CacheClient;

namespace Mc.Settlement.Service.HostWin
{
    class Program
    {
        static void Main(string[] args)
        {
            var host = new HostBuilder()
                 .ConfigureHostConfiguration(configHost =>
                 {
                     configHost.SetBasePath(Directory.GetCurrentDirectory());
                     //configHost.AddJsonFile("hostsettings.json", optional: true);
                     configHost.AddEnvironmentVariables();
                     //configHost.AddCommandLine(args);
                 })
                 .ConfigureAppConfiguration((hostContext, configApp) =>
                 {
                     configApp.AddJsonFile("appsettings.json", optional: true);
                     //configApp.AddEnvironmentVariables(prefix: "PREFIX_");
                     //configApp.AddCommandLine(args);
                 })
                 .ConfigureServices((hostContext, services) =>
                 {
                     services.AddSingleton(services);
                     services.AddSingleton<IHostLifetime, TopshelfLifetime>();
                     services.AddHostedService<LifetimeEventsHostedService>();

                     //services.AddHttpClient("setttlement.service", t =>
                     //{
                     //    t.BaseAddress = new Uri(hostContext.Configuration.GetValue<string>("Settlement.Service.Url"));
                     //    t.DefaultRequestHeaders.Add("Cache-Control", "no-cache");
                     //});
                     //配置

                     services.Configure<RabbitMqSetting>(hostContext.Configuration.GetSection("RabbitMqSetting"));
                     services.Configure<MongoDBSetting>(hostContext.Configuration.GetSection("MongoDBSetting"));
                     services.Configure<ONSSetting>(hostContext.Configuration.GetSection("ONSSetting"));
                     services.Configure<ClientConfiguration>(hostContext.Configuration.GetSection("RedisSetting"));
                     //mongodb
                     var mongodbsetting = services.BuildServiceProvider().GetService<IOptions<MongoDBSetting>>().Value;
                     Repository.RepositoryExtension.AddRepositoryOptions(services, mongodbsetting);
                     Repository.RepositoryExtension.AddBasicRepositories(services);
                     //cache
                     Mc.Settlement.Cache.CacheExtensions.AddService(services);
                     //rabbitmq
                     Mc.Settlement.MQ.MQExtensions.AddService(services);
                     //ons
                     BusinessExtensions.AddService(services);
                     //service
                     //Mc.Settlement.CheckTransaction.TransactionExtensions.AddService(services);
                     Mc.Settlement.Service.ServiceExtensions.AddService(services);

                 })
                 .ConfigureLogging((hostContext, configLogging) =>
                 {
                     configLogging.AddConfiguration(hostContext.Configuration.GetSection("Logging"));
                     configLogging.AddConsole();
                     //configLogging.AddDebug();
                     configLogging.AddNLog();
                     NLog.LogManager.LoadConfiguration("SettlementNlog.config");
                 });
            //.UseConsoleLifetime();
            //.Build();
            //host.Run();
            //host.Build();
            HostFactory.Run(t =>
            {
                t.SetServiceName("Settlement.WinHost");
                t.SetDisplayName("结算中心服务");
                t.SetDescription("结算中心服务");
                t.Service<IHost>(s =>
                {
                    s.ConstructUsing(() => host.Build());
                    s.WhenStarted(h => h.StartAsync());
                    s.WhenStopped(h => h.StopAsync());
                });
            });
            System.Threading.Thread.Sleep(-1);
        }
    }
}
