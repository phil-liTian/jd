using Mallcoo.Extensions.Hosting;
using Mallcoo.Mall.BaseRepository;
using Mallcoo.Mall.Task.Core;
using Mc.Mall.MP.Job;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Raven.Rpc.HttpProtocol;

IHost host = Host.CreateDefaultBuilder(args).ConfigureMallcooHosting(options => { 
    options.EnableMinThreads = true;
    options.AllowSynchronousIO = true;
})
    .ConfigureServices((builder, services) =>
    {
        services.AddServices(builder.Configuration);
        services.AddHostedService<CallBackQRCodeService>();
        services.AddHostedService<DeliveryPointListService>();
        services.AddHostedService<GeneratePDFService>();
        services.AddHostedService<GenerateQRCodeService>();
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

Mc.MultiMedia.OSS.Client.Core.PubUtil.AddHttpContextAccessor(
    builder.Services.BuildServiceProvider().GetService<IHttpContextAccessor>()
);

var rpcClient_OPService = new RpcHttpClient(ConfigHelper.Service_OPService, timeout: 15000);
Mc.OPService.Client.APIClient.Init(rpcClient_OPService);
RepositoryContainer.SetServiceProvider(host.Services);

await host.RunAsync();
