using Mallcoo.Extensions.Hosting;
using Mc.CatCoupon.Job;
using Mc.CatCoupon.Job.HostWins;
using Mc.CatCoupon.Repository;
using Mc.CatCoupon.Util;
using Mc.MessageCenter.Client.Std;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Raven.Rpc.HttpProtocol;

IHost host = Host.CreateDefaultBuilder(args)
        .ConfigureMallcooHosting(options =>
        {
            options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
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
         DBConfigHelp.Init();
         ConfigHelper.Init();

         IOCRegister.InitIOCRegister(services, _configuration);
         services.AddSingleton<JobApplication>();
         services.AddHostedService<Worker>();

         #region 客户端初始化
         //初始化[消息中心服务]
         TemplateMessageService.Init(new RpcHttpClient(ConfigHelper.Service_MessageCenter));

         //卡券初始化
         Mc.Coupon.API.Client.V1.CouponAPIClient.Init(new RpcHttpClient(ConfigHelper.Service_Coupon2, timeout: 30000));

         //消息中心
         var msgServiceRpc = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigHelper.Service_MessageCenter);
         Mc.MessageCenter.Client.Std.NewsMessageService.Init(msgServiceRpc);

         //初始化屈博用户中心接口
         Mc.ClientUser.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigHelper.Service_User));
         #endregion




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
