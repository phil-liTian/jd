using Com.Ctrip.Framework.Apollo;
using Mallcoo.AspNetCore.Tracing;
using Mallcoo.AspNetCore.Tracing.Filters;
using Mallcoo.Extensions.Hosting;
using Mc.PayCenter.JobHost;
using Mc.PayCenter.SDK.ChannelPay;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Cache;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Raven.Rpc.HttpProtocol;
using System.Text;

IHost host = Host.CreateDefaultBuilder(args)
     .ConfigureAppConfiguration((hostContext, config) =>
     {
         config.AddApollo(config.Build().GetSection("Apollo")).AddDefault();
     })
    .ConfigureMallcooHosting(options =>
    {
        options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志

        // options.EnableThreadPoolInfoLog = true; // 启用线程日志（日志间隔时间为WriteThreadPoolInfoInMilliseconds）
        // options.AllowSynchronousIO = true; // 兼容旧版组件中同步读取Request Body问题，不建议

    })


     .ConfigureServices((hostContext, services) =>
     {
         services.AddControllers(options =>
         {
             options.Filters.Add<TracingAttribute>();
         });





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
         services.AddSingleton<JobApplication>();
         services.AddSingleton<IDistributedCache, RedisDistributedCache>();

         #region 客户端初始化

         //用户中心服务
         var userUrl = _configuration.GetValue<string>("UserService");
         var userService = new RpcHttpClient(userUrl, timeout: 3000);
         Mc.Consume.Service.Client.APIClient.Init(userService);
         Mc.ClientUser.Service.Client.APIClient.Init(userService);

         //消息服务已下线，msg.service.mallcoo.cn
         //var serverHost = _configuration.GetValue<string>("ServerHost");
         //TemplateMessageService.Init(new RpcHttpClient(serverHost));

         var parkService = new RpcHttpClient(_configuration.GetValue<string>("ParkService"));
         Mc.Park.Service.Client.ServiceClient.Init(parkService);

         //商场服务
         var mallService = new RpcHttpClient(_configuration.GetValue<string>("MallService"));
         Mc.Mall.Client.APIClient.Init(mallService);
         //opService
         var opService = new RpcHttpClient(_configuration.GetValue<string>("OpService"));
         Mc.OPService.Client.APIClient.Init(opService);

         //发票中心注册tracing
         var invoiceService = new RpcHttpClient(_configuration.GetValue<string>("InvoiceCenterService"));
         Mc.InvoiceCenter.Client.APIClient.Init(invoiceService);

         //ChannelPayService服务
         var channelPayService = new RpcHttpClient(_configuration.GetValue<string>("ChannelPayService"));
         ChannelPayService.Init(channelPayService);
         #endregion
         //註冊EncodingProvider的方法
         Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

         services.AddHostedService<Worker>();

         GlobalAppContext.ServicesCollection = services;
         GlobalAppContext.ServiceProvider = services.BuildServiceProvider();
     })
    .ConfigureWebHostDefaults(webBuilder =>
    {
        webBuilder.ConfigureMallcooTracing("Tracing");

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
