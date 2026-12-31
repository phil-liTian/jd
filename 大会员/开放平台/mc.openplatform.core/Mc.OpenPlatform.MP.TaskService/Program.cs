using Mallcoo.Extensions.Hosting;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.MP.TaskService;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;

IHost host = Host.CreateDefaultBuilder(args).ConfigureMallcooHosting(options => { 
    options.EnableMinThreads = true;
})
    .ConfigureServices((builder, services) =>
    {
        services.AddServices(builder.Configuration);
        services.AddSingleton<ThirdPartyShopCodeService>();
        services.AddHostedService<Worker>();
    }).ConfigureWebHostDefaults(webBuilder =>
    {
        webBuilder.Configure(app =>
        {
            app.UseMallcooHandler(options =>
            {
                options.EnableBuffering = true;
            });
            app.UseRouting();
        });
    })
    .Build();
ConfigHelper.Init();
RepositoryContainer.SetServiceProvider(host.Services);
await host.RunAsync();