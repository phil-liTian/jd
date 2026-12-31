using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.MP;
using Mallcoo.AspNetCore.Tracing;
using Mallcoo.AspNetCore.Tracing.Filters;
using Mc.CatCoupon.MP.WebSite.Core;
using Mc.CatCoupon.MP.WebSite.Filters;
using Mc.CatCoupon.Repository;
using Mc.CatCoupon.Util;
using Mc.MPUserIdentity.AuthService.Client;
using Raven.Rpc.HttpProtocol.Tracing;

var builder = WebApplication.CreateBuilder(args);


// 【必须】启用猫酷基础依赖
builder.ConfigureMallcooMPHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    options.AllowSynchronousIO = true; // 兼容旧版组件中同步读取Request Body问题
    options.MPAuthServiceClientUri = builder.Configuration.GetSection("Service_MPAuth").Get<string>(); // MP后台用户授权地址
    options.EnableModelBindFromBodyOrForm = true;
});


builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<TracingAttribute>();
    options.Filters.Add<McErrorFilterAttribute>();
})
  .AddNewtonsoftJson(option =>
  {
      option.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
  })
  .AddTextFormatters();

builder.ConfigureMallcooTracing("Tracing"); // appsettings.json配置

builder.Services.AddCors(option => option.AddPolicy("Cors", policy => policy
    .AllowAnyHeader()
    .AllowAnyMethod()
    .SetIsOriginAllowed(origin => true)
    .AllowCredentials()));

var services = builder.Services;
services.AddSingleton(services);
var configuration = builder.Configuration;
IOCRegister.InitIOCRegister(services, configuration);

GlobalAppContext.ServiceProvider = services.BuildServiceProvider();
GlobalAppContext.ServicesCollection = services;


var configContainer = configuration.Get<GlobalConfigContainer>();

GlobalConfigContainerUtil.Init(configContainer);


DBConfigHelp.Init();

WebConfig.Init();


//初始化屈博用户中心接口
Mc.ClientUser.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_User));

//授权登陆初始化
AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_MPAuth));

//初始化OPService
var opServiceRhc = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_OPService);
opServiceRhc.RegistTracing();
Mc.OPService.Client.APIClient.Init(opServiceRhc);

//初始化卡券客户端
Mc.Coupon.API.Client.V1.CouponAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_Coupon2));


//初始化小程序后台客户端      
Mallcoo.LiteApp.API.Client.Std.LiteAppServiceClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_LiteApp));


//消息中心
var msgServiceRpc = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_MessageCenter);
Mc.MessageCenter.Client.Std.NewsMessageService.Init(msgServiceRpc);





//检测文件夹是否存在，存在则删除。
string folder = DateTime.Now.AddDays(-1).ToString("yyyyMMdd");

var fileAddres = "~/ExportErrorList/" + folder + "/";

if (Directory.Exists(ServerPathUtil.GetServerPath(fileAddres)))
{
    DirectoryInfo dir = new DirectoryInfo(ServerPathUtil.GetServerPath(fileAddres));
    if (dir.Exists)
    {
        DirectoryInfo[] childs = dir.GetDirectories();
        foreach (DirectoryInfo child in childs)
        {
            child.Delete(true);
        }
        dir.Delete(true);
    }
}



var app = builder.Build();



// 【必须】使用猫酷基础依赖
app.UseMallcooMPHandler(options =>
{
    options.EnableBuffering = true; // 支持多次读取Request Body问题

});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();
app.UseCors("Cors");
app.UseAuthorization();

app.MapControllerRoute(
    name: "Default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
