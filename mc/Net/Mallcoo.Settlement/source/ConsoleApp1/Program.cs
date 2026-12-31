using Mc.Settlement.Business;
using Mc.Settlement.Service.HostWin;
using Mc.Settlement.Utils;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Topshelf;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            var host = new HostBuilder()
                 .ConfigureHostConfiguration(configHost =>
                 {
                     configHost.SetBasePath(Directory.GetCurrentDirectory());
                     configHost.AddJsonFile("hostsettings.json", optional: true);
                     configHost.AddEnvironmentVariables();
                     //configHost.AddCommandLine(args);
                 })
                 .ConfigureAppConfiguration((hostContext, configApp) =>
                 {
                     configApp.AddJsonFile("appsettings.json", optional: true);
                     configApp.AddJsonFile(
                         $"appsettings.{hostContext.HostingEnvironment.EnvironmentName}.json",
                         optional: true);
                     //configApp.AddEnvironmentVariables(prefix: "PREFIX_");
                     //configApp.AddCommandLine(args);
                 })
                 .ConfigureServices((hostContext, services) =>
                 {
                     services.AddSingleton(services);
                     services.AddSingleton<IHostLifetime, TopshelfLifetime>();
                     services.AddHostedService<LifetimeEventsHostedService>();
                     //配置

                     services.Configure<RabbitMqSetting>(hostContext.Configuration.GetSection("RabbitMqSetting"));
                     services.Configure<MongoDBSetting>(hostContext.Configuration.GetSection("MongoDBSetting"));
                     services.Configure<ONSSetting>(hostContext.Configuration.GetSection("ONSSetting"));

                     //mongodb
                     var mongodbsetting = services.BuildServiceProvider().GetService<IOptions<MongoDBSetting>>().Value;
                     Mc.Settlement.Repository.RepositoryExtension.AddRepositoryOptions(services, mongodbsetting);
                     Mc.Settlement.Repository.RepositoryExtension.AddBasicRepositories(services);
                     //rabbitmq
                     Mc.Settlement.MQ.MQExtensions.AddService(services);
                     //ons
                     BusinessExtensions.AddService(services);
                     //service
                     Mc.Settlement.CheckTransaction.TransactionExtensions.AddService(services);
                     Mc.Settlement.Service.ServiceExtensions.AddService(services);

                 })
                 .ConfigureLogging((hostContext, configLogging) =>
                 {
                     //configLogging.AddConfiguration(hostContext.Configuration.GetSection("Logging"));
                     //configLogging.AddConsole();
                     //configLogging.AddDebug();
                     //configLogging.AddNLog();
                     //NLog.LogManager.LoadConfiguration("SettlementNlog.config");
                 });
            //.UseConsoleLifetime();
            //.Build();
            //host.Run();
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
            /*
            //依赖注入
            IServiceCollection services = ServiceCollectionContainer.services;
            var builder = new ConfigurationBuilder()
           .SetBasePath(System.AppDomain.CurrentDomain.BaseDirectory)
           .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            IConfigurationRoot configuration = builder.Build();

            services.AddSingleton<IHostLifetime, TopshelfLifetime>();
            services.AddHostedService<LifetimeEventsHostedService>();

            services.Configure<RabbitMqSetting>(configuration.GetSection("RabbitMqSetting"));
            services.Configure<MongoDBSetting>(configuration.GetSection("MongoDBSetting"));
            services.Configure<ONSSetting>(configuration.GetSection("ONSSetting"));

            //mongodb
            var mongodbsetting = services.BuildServiceProvider().GetService<IOptions<MongoDBSetting>>().Value;
            Mc.Settlement.Repository.RepositoryExtension.AddRepositoryOptions(services, mongodbsetting);
            Mc.Settlement.Repository.RepositoryExtension.AddBasicRepositories(services);
            BusinessExtensions.AddService(services);
            //rabbitmq
            Mc.Settlement.MQ.MQExtensions.AddService(services);
            //ons
            BusinessExtensions.AddService(services);
            ServiceCollectionContainer.services.BuildServiceProvider();
            */
        }
    }
}
