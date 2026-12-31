using DayuechengShopJob;
using Mallcoo.Extensions.Hosting;
using Mc.Mall.MP.Repository;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

IHost host = Host.CreateDefaultBuilder(args).ConfigureMallcooHosting(options => {
    options.EnableMinThreads = true;
    options.AllowSynchronousIO = true;
})
    .ConfigureServices((builder, services) =>
    {
        services.AddServices(builder.Configuration);
        services.AddHostedService<ShopService>();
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

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpContextAccessor();
RepositoryContainer.SetServiceProvider(host.Services);

await host.RunAsync();
