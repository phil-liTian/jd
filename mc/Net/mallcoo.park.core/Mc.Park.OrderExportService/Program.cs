using Mallcoo.Extensions.Hosting;
using Mc.Park.Entity;
using Mc.Park.OrderExportService;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;

IHost host = Host.CreateDefaultBuilder(args).ConfigureMallcooHosting(options => { options.EnableMinThreads = true; })
    .ConfigureServices((builder, services) =>
    {
        services.AddServices(builder.Configuration);
        services.AddSingleton<OrderExportService>();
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
RepositoryContainer.SetServiceProvider(host.Services);
await host.RunAsync();
