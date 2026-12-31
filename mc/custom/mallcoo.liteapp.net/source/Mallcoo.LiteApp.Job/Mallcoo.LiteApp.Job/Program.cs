using Mallcoo.Extensions.Configuration.K8S;
using Mallcoo.Extensions.Hosting;
using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Cache;
using Mallcoo.LiteApp.Job;
using Mallcoo.LiteApp.Job.Core;
using Mallcoo.LiteApp.Job.HostWins;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;

IHost host = Host.CreateDefaultBuilder(args).InitCustomConfiguration()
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
         ConfigHelper.Init();
         IOCRegister.InitIOCRegister(services, _configuration);
         services.AddSingleton<JobApplication>();

         #region 客户端初始化
         Mc.OPService.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(System.Configuration.ConfigurationManager.AppSettings["Service_OPService"]));
         Mallcoo.LiteApp.Manager.LiteApp2.LiteApp2ServiceClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(System.Configuration.ConfigurationManager.AppSettings["Service_LiteApp2Service"]));

         #endregion
         services.AddSingleton<IDistributedCache, RedisDistributedCache>();
         services.AddHostedService<Worker>();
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