using Mallcoo.Extensions.Hosting;
using Mc.ClientUser.Business;
using Mc.ClientUser.ReceiptVerifyService.Worker;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;

IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureMallcooHosting(options =>
    {
        options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    })
    .ConfigureServices(services =>
    {
        GlobalService.Init();
        services.AddBuisinessAndRepositoryContainer();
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
