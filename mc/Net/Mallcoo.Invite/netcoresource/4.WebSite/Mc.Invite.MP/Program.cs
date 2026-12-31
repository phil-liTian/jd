using Mallcoo.AspNetCore.MP;
using Mallcoo.AspNetCore.Tracing;
using Mallcoo.AspNetCore.Tracing.Filters;
using Mallcoo.Extensions.Hosting.Enums;
using MallCoo.Framework.MongoDB;
using Mc.Invite.ClientApp.Repository;
using Mc.Invite.Util;
using Mc.Custom.MP.Repository;
using System.Net.Http.Headers;
using Mallcoo.Extensions.Configuration.K8S;

var builder = WebApplication.CreateBuilder(args);
builder.InitCustomConfiguration();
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
    //options.Filters.Add<ExceptionAttribute>();
});

builder.Services.AddMpRepositorys(new MongoClientOptions
{
    ConnString = builder.Configuration.GetConnectionString("MongoDB_Invit"),
    DbName = "SP_Custom",
    Sequence = new MongoSequence()
});

builder.Services.AddRepositorys(new MongoClientOptions
{
    ConnString = builder.Configuration.GetConnectionString("MongoDB_Lease"),
    DbName = "SP_Custom",
    Sequence = new MongoSequence()
});


Mc.Coupon.API.Client.V1.CouponAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(builder.Configuration["CardVoucherService"]));
Mc.Incentive.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(builder.Configuration["IncentiveService"]));
Mc.Tuan.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(builder.Configuration["TuanUrl"]));
Mallcoo.PMS.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(builder.Configuration["PMS_Service"]));
Mc.Invite.AllAPIClient.EnterpriseAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(builder.Configuration["Enterprise_Service"]));
Mc.Mall.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(builder.Configuration["MallService"]));
Mc.ClientUser.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(builder.Configuration["UserService"]));
Mc.PayCenter.Client.PayService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(builder.Configuration["PayService"]));
Mc.MessageCenter2.Client.Std.MessageService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(builder.Configuration["MesageCenterService"]));

builder.Services.AddHttpClient("LeaseCustomService", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["LeaseCustomService"]);
    client.DefaultRequestHeaders.Accept.Clear();
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
});

builder.ConfigureMallcooTracing("Tracing");

ServiceContainer.RootServiceProvider = builder.Services.BuildServiceProvider();
Mc.Custom.Util.ServiceContainer.RootServiceProvider = builder.Services.BuildServiceProvider();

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
