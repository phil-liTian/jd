using Mallcoo.Extensions.Hosting;
using Mallcoo.Park.ParkingSevice;
using Mc.Park.Entity;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;

IHost host = Host.CreateDefaultBuilder(args).ConfigureMallcooHosting(options =>
{
    options.EnableMinThreads = true;
    options.AllowSynchronousIO = true;
})
    .ConfigureServices((builder, services) =>
    {
        services.AddServices(builder.Configuration);
        services.AddSingleton<ParkingService>();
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
