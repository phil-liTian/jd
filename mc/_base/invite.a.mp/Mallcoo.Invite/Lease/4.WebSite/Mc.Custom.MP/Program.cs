using Mallcoo.AspNetCore.MP;
using Mallcoo.AspNetCore.Tracing;
using Mallcoo.AspNetCore.Tracing.Filters;
using Mallcoo.Extensions.Hosting.Enums;
using MallCoo.Framework.MongoDB;
using Mc.Custom.Util;
using Mc.Custom.MP.Repository;
using Microsoft.AspNetCore.Builder;
using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

//启用猫酷基础依赖
builder.ConfigureMallcooMPHosting(options => {
    options.EnableMinThreads = true;
    options.AllowSynchronousIO = true;
    options.MPAuthServiceClientUri = builder.Configuration.GetSection("SiteDomain_CMSAuthService").Get<string>(); // MP后台用户授权地址
    options.EnableModelBindFromBodyOrForm = true;
    options.EnableNewtonsoftJson = true;
    options.EnableWebOptimizer = false;
});

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<TracingAttribute>();
});

builder.Services.AddRepositorys(new MongoClientOptions
{
    ConnString = builder.Configuration.GetConnectionString("MongoDB_Custom"),
    DbName = "SP_Custom",
    Sequence = new MongoSequence()
});

builder.Services.AddHttpClient("LeaseCustomService", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["LeaseCustomService"]);
    client.DefaultRequestHeaders.Accept.Clear();
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
});

Mc.Mall.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(builder.Configuration["MallService"]));
Mc.ClientUser.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(builder.Configuration["UserService"]));
Mc.PayCenter.Client.PayService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(builder.Configuration["PayService"]));
Mallcoo.PMS.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(builder.Configuration["PMS_Service"]));

builder.ConfigureMallcooTracing("Tracing");

ServiceContainer.RootServiceProvider = builder.Services.BuildServiceProvider();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseMallcooMPHandler(options =>
{
    options.EnableDoubleSlashHandler = DoubleSlashHandlerType.ALL; // 启用URL中多斜杠问题兼容，默认不启用
    options.EnableBuffering = true; // 支持多次读取Request Body问题
});

app.UseStaticFiles();
app.UseRouting();
app.MapAreaControllerRoute(
    name: "OAM",
    areaName: "OAM",
    pattern: "oam/{controller}/{action}",
    defaults: new { controller = "Lease", action = "Index" }
);
app.MapDefaultControllerRoute();

app.Run();
