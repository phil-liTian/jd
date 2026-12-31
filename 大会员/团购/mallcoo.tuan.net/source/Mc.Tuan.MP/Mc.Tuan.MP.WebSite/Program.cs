using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.MP;
using Mallcoo.AspNetCore.Tracing;
using Mallcoo.AspNetCore.Tracing.Filters;
using Mc.MPUserIdentity.AuthService.Client;
using Mc.Tuan.Config;
using Mc.Tuan.MP.WebSite.Util;
using Mc.Tuan.TaskLib;
using Mc.Tuan.TaskLib.RabbitMQ;
using Mc.Tuan.TaskLib.Storage.Mongo;
using Mc.Tuan.Util;

var builder = WebApplication.CreateBuilder(args);


// 【必须】启用猫酷基础依赖
builder.ConfigureMallcooMPHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    options.AllowSynchronousIO = true; // 兼容旧版组件中同步读取Request Body问题
    options.MPAuthServiceClientUri = builder.Configuration.GetSection("Service_MPAuth").Get<string>(); // MP后台用户授权地址
    options.EnableModelBindFromBodyOrForm = true;
    options.EnableWebOptimizer = false;
});


builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<TracingAttribute>();
})
  .AddNewtonsoftJson(option =>
  {
      option.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
  })
  .AddTextFormatters();

builder.Services.AddCors(option => option.AddPolicy("Cors", policy => {
    policy.WithOrigins("mallcoo.cn");
    policy.AllowAnyHeader()
    .AllowAnyMethod()
    .SetIsOriginAllowed(origin => true)
    .AllowCredentials();

}));

builder.ConfigureMallcooTracing("Tracing"); // appsettings.json配置

var services = builder.Services;
services.AddSingleton(services);
var configuration = builder.Configuration;
IOCRegister.InitIOCRegister(services, configuration);

builder.Services.AddSingleton<TaskBoot, TaskBoot>();
builder.Services.AddSingleton<TaskCenter, TaskCenter>();
builder.Services.AddSingleton<TaskRepository, TaskRepository>();
builder.Services.AddSingleton<MQTaskStorage, MQTaskStorage>();
GlobalAppContext.ServiceProvider = services.BuildServiceProvider();
GlobalAppContext.ServicesCollection = services;

//builder.Services.AddControllersWithViews();



var configContainer = configuration.Get<GlobalConfigContainer>();

GlobalConfigContainerUtil.Init(configContainer);


//授权登陆初始化
AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_MPAuth));

//会员初始化
Mc.ClientUser.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_ClientUserMP));

var payRpc = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_PayCenter);
Mc.PayCenter.Client.PayService.Init(payRpc);

var couponRpc2 = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigContainer.Service_Coupon_v2);
Mc.Coupon.API.Client.V1.CouponAPIClient.Init(couponRpc2);

//付费会员
var memberRpc = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigContainer.Service_Member);
Mc.MemberPro.Service.Client.APIClient.Init(memberRpc);
//维保
var pmsClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigContainer.PMS_Service);
Mallcoo.PMS.Client.APIClient.Init(pmsClient);

//var msgRpc = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigContainer.Service_MsgCenter);
//Mc.MessageCenter.Client.Std.TemplateMessageService.Init(msgRpc);

TaskBoot _taskBoot = new TaskBoot();
_taskBoot.Start();

Mallcoo.BzLog.RMQ.RabbitMQClient.Init("RabbitMQ_BzLog");


//企微
var enterpriseRpc = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigContainer.Enterprise_Service);
//enterpriseRpc.RegistTracing("TuanAPI", "团购API", ConfigContainer.Enviroment);
Mc.Tuan.AllClientService.EnterpriseServiceClient.Init(enterpriseRpc);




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
