using Mallcoo.Extensions.Hosting;
using Mc.Settlement.Business;
using Mc.Settlement.Repository;
using Mc.Settlement.TaskService.Worker;
using Mc.Settlement.Utils;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Raven.CacheClient;

IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureMallcooHosting(options =>
    {
        options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    })
    .ConfigureServices((hostContext, services) =>
    {
        services.AddSingleton(services);
        //配置

        services.Configure<RabbitMqSetting>(hostContext.Configuration.GetSection("RabbitMqSetting"));
        services.Configure<MongoDBSetting>(hostContext.Configuration.GetSection("MongoDBSetting"));
        services.Configure<ONSSetting>(hostContext.Configuration.GetSection("ONSSetting"));
        services.Configure<ClientConfiguration>(hostContext.Configuration.GetSection("RedisSetting"));
        //mongodb
        var mongodbsetting = services.BuildServiceProvider().GetService<IOptions<MongoDBSetting>>().Value;
        RepositoryExtension.AddRepositoryOptions(services, mongodbsetting);
        RepositoryExtension.AddBasicRepositories(services);
        //cache
        Mc.Settlement.Cache.CacheExtensions.AddService(services);
        //rabbitmq
        Mc.Settlement.MQ.MQExtensions.AddService(services);
        //ons
        BusinessExtensions.AddService(services);
        //service
        //Mc.Settlement.CheckTransaction.TransactionExtensions.AddService(services);
        Mc.Settlement.Service.ServiceExtensions.AddService(services);
        services.AddHostedService<Worker>();
    })
    .ConfigureWebHostDefaults(webBuilder =>
    {
        webBuilder.Configure(app =>
        {
            app.UseMallcooHandler(options =>
            {
            });
            app.UseRouting();
        });
    })
    .Build();

await host.RunAsync();
