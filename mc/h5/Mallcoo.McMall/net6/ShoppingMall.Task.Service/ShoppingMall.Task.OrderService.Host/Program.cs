using Mallcoo.Extensions.Hosting;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.Host;
using System.Globalization;

IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureMallcooHosting(options =>
    {
        options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    })
    .ConfigureServices(services =>
    {
        StartInit.Init();
        services.AddRepositoryContainer("ShoppingMall.Open.Repository");
        services.AddRepositoryContainer("ShoppingMall.Task.Repository");
        services.AddRepositoryContainer("ShoppingMall.General");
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

//如果不设置，则拼接字符串时使用DateTime.Now在本地和k8s中的格式会不一样，导致mysql数据异常
var customCulture = new CultureInfo("zh-CN");
// 设置自定义的日期时间格式
customCulture.DateTimeFormat.ShortDatePattern = "yyyy/M/d";
customCulture.DateTimeFormat.LongTimePattern = "HH:mm:ss";
CultureInfo.DefaultThreadCurrentCulture = customCulture;
CultureInfo.DefaultThreadCurrentUICulture = customCulture;

await host.RunAsync();

