using Mallcoo.Extensions.Hosting;
using Mc.ClientUser.Business;
using Mc.ClientUser.SyncMemberService.Worker;
using Mc.HF.Staging.Client.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;

IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureMallcooHosting(options =>
     {
         options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
     })
    .ConfigureServices((context, services) =>
    {
        GlobalService.Init();
        services.AddStagingService(context.Configuration);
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
