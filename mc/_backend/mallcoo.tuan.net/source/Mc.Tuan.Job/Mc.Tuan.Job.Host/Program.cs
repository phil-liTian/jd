using Mallcoo.Extensions.Hosting;
using Mc.Tuan.AllClientService;
using Mc.Tuan.Job.Host;
using Mc.Tuan.TaskLib;
using Mc.Tuan.TaskLib.Storage.Mongo;
using Mc.Tuan.Util;
using Mc.Tuan.Util.Cache;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;

IHost host = Host.CreateDefaultBuilder(args)
        .ConfigureMallcooHosting(options =>
        {
            options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志

            // options.EnableThreadPoolInfoLog = true; // 启用线程日志（日志间隔时间为WriteThreadPoolInfoInMilliseconds）
            // options.AllowSynchronousIO = true; // 兼容旧版组件中同步读取Request Body问题，不建议
        })

     .ConfigureServices((hostContext, services) =>
     {
         var _configuration = hostContext.Configuration;
         //设置配置
         try
         {
             Mallcoo.AspNetCore.ConfigurationManager.Of(_configuration);
             foreach (var item in _configuration.GetChildren())
             {
                 if (string.IsNullOrWhiteSpace(item.Value))
                 {
                     continue;
                 }
                 System.Configuration.ConfigurationManager.AppSettings[item.Key] = item.Value;
             }
         }
         catch { }

         var configContainer = _configuration.Get<GlobalConfigContainer>();
         //初始化配置
         GlobalConfigContainerUtil.Init(configContainer);


         services.AddSingleton(services);

         IOCRegister.InitIOCRegister(services, _configuration);

         services.AddSingleton<IDistributedCache, RedisDistributedCache>();
         services.AddSingleton<Boot>();
         services.AddSingleton<TaskBoot, TaskBoot>();
         services.AddSingleton<TaskCenter, TaskCenter>();
         services.AddSingleton<TaskRepository, TaskRepository>();
         services.AddHostedService<Worker>();

         services.AddSingleton<ClientUserService, ClientUserService>();
         services.AddSingleton<CouponService, CouponService>();
         services.AddSingleton<MallService, MallService>();

         services.AddSingleton<MessageCenterService, MessageCenterService>();
         services.AddSingleton<PmsService, PmsService>();
         //services.BuildServiceProvider().GetService<TuanCouponRuleMQService>().SubScribeRuleEngine();
         GlobalAppContext.ServicesCollection = services;
         GlobalAppContext.ServiceProvider = services.BuildServiceProvider();
     })
        .ConfigureWebHostDefaults(webBuilder =>
        {

            webBuilder.Configure(app =>
            {
                app.UseMallcooHandler(options =>
                {
                    // options.EnableBuffering = true; // 支持多次读取Request Body问题，兼容旧版接口使用

                });
                app.UseRouting();
            });
        })
    .Build();

await host.RunAsync();
