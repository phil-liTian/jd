using Mallcoo.AspNetCore.MP;
using Mallcoo.AspNetCore.Tracing;
using Mallcoo.AspNetCore.Tracing.Filters;
using Mallcoo.Extensions.Hosting.Enums;
using Mc.MPUserIdentity.AuthService.Client;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Cache;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Raven.Rpc.HttpProtocol;

var builder = WebApplication.CreateBuilder(args);

//启用猫酷基础依赖
builder.ConfigureMallcooMPHosting(options => {
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    options.AllowSynchronousIO = true;
    options.MPAuthServiceClientUri = builder.Configuration.GetSection("Service_MPAuth").Get<string>(); // MP后台用户授权地址
    options.EnableModelBindFromBodyOrForm = true;
    options.EnableNewtonsoftJson = false;
    options.EnableWebOptimizer = false;
});

builder.Services.AddCors(option => option.AddPolicy("Cors", policy => policy
    .AllowAnyHeader()
    .AllowAnyMethod()
    .SetIsOriginAllowed(origin => true)
    .AllowCredentials()));

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<TracingAttribute>();
    options.Filters.Add<PayCenterExceptionAttribute>();
})
  .AddNewtonsoftJson(option =>
  {
      option.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
      option.SerializerSettings.ContractResolver = new DefaultContractResolver();
      option.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
  });

builder.ConfigureMallcooTracing("Tracing"); // appsettings.json配置



var services = builder.Services;



var configuration = builder.Configuration;
IOCRegister.InitIOCRegister(services, configuration);


services.AddSingleton<IDistributedCache, RedisDistributedCache>();

GlobalAppContext.ServiceProvider = services.BuildServiceProvider();
GlobalAppContext.ServicesCollection = services;

var configContainer = configuration.Get<GlobalConfigContainer>();
//初始化配置
GlobalConfigContainerUtil.Init(configContainer);
#region 客户端初始化

AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_MPAuth));
string opServiceUrl = System.Configuration.ConfigurationManager.AppSettings["OpService"];
Mc.OPService.Client.APIClient.Init(new RpcHttpClient(opServiceUrl));


string payServiceUrl = System.Configuration.ConfigurationManager.AppSettings["PayService"];
Mc.PayCenter.Client.PayService.Init(new RpcHttpClient(payServiceUrl));

string settlementServiceDomain = System.Configuration.ConfigurationManager.AppSettings["SettlementServiceDomain"];
Mc.Settlement.Service.Client.APIClient.Init(new RpcHttpClient(settlementServiceDomain));

//邮件服务
string emailServiceDomain = System.Configuration.ConfigurationManager.AppSettings["EmailServiceDomain"];
Mc.Mail.Client.Std.MailService.Init(new RpcHttpClient(emailServiceDomain));

//邮件服务
string payChannelServiceUrl= System.Configuration.ConfigurationManager.AppSettings["PayChannelService"];
Mc.PayCenter.Service.ChannelPay.ChannelPayService.Init(new RpcHttpClient(payChannelServiceUrl));

#endregion


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
//app.UseCustomStaticFilesWithBdl();

app.UseMallcooMPHandler(options =>
{
    options.EnableDoubleSlashHandler = DoubleSlashHandlerType.ALL; // 启用URL中多斜杠问题兼容，默认不启用
    options.EnableBuffering = true; // 支持多次读取Request Body问题
});


app.Use(async (context, next) =>
{
    if (context.Request.Path.HasValue && context.Request.Path.Value.Contains(".js"))
    {
        context.Request.Path = context.Request.Path.Value.ToLower();
    }
    await next(context);
});
app.UseStaticFiles();


app.UseRouting();
app.UseCors("Cors");
app.UseAuthorization();

//注册路由
//RouteConfig.RegisterRoutes(app);
app.MapControllerRoute(
    name: "Default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();



