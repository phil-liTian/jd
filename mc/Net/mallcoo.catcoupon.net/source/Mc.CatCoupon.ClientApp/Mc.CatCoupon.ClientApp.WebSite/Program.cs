using Mallcoo.AspNetCore.Converters;
using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mobile.Hybrid;
using Mallcoo.Extensions.Hosting.Enums;
using Mc.CatCoupon.ClientApp.WebSite;
using Mc.CatCoupon.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true;
    options.AllowSynchronousIO = true;
    options.EnableExceptionFilter = true;
    options.NewtonsoftJsonDateTimeFormat = "yyyy-MM-dd HH:mm:ss";
});
// Add services to the container.
builder.Services.AddControllersWithViews().ConfigureApiBehaviorOptions(options =>
{
    // WARNING!!! 兼容旧版（不使用Model参数校验）（如：请求参数中枚举值不存在，则会返回400错误）
    options.SuppressModelStateInvalidFilter = true;
})
    .AddNewtonsoftJson(options =>
    {
        // 启用null值和空字符串转换为值类型报错问题的Converter
        options.SerializerSettings.Converters.Add(new CustomNumbericDefaultValueConverter());
        // 修改时间的序列化方式
        options.SerializerSettings.Converters.Add(new IsoDateTimeConverter() { DateTimeFormat = "yyyy-MM-dd HH:mm:ss" });
        options.SerializerSettings.ContractResolver = new DefaultContractResolver();
        options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    })
    // 兼容text/plain和text/html的请求
    .AddTextFormatters(); ;





builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSingleton<Mc.ClientUser.Auth.CacheClient.UserAuthClient, Mc.ClientUser.Auth.CacheClient.UserAuthClient>();
var services = builder.Services;

services.AddSingleton(services);
var configuration = builder.Configuration;
var configContainer = configuration.Get<GlobalConfigContainer>();
//初始化配置
GlobalConfigContainerUtil.Init(configContainer);
WebConfig.Init();
GlobalAppContext.ServicesCollection = services;
GlobalAppContext.ServiceProvider = services.BuildServiceProvider();


//初始化
#region 初始化OPService的接口服务
var opRpc = new RpcHttpClient(WebConfig.Service_OPService);
opRpc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
Mc.OPService.Client.APIClient.Init(opRpc);
#endregion

#region 初始化用户中心服务
var userServiceRpc = new RpcHttpClient(WebConfig.Service_User);
userServiceRpc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
Mc.ClientUser.Service.Client.APIClient.Init(userServiceRpc);
#endregion

#region 初始化卡卷V2接口服务
var cvServiceRpc2 = new RpcHttpClient(WebConfig.Service_Coupon2);
cvServiceRpc2.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
Mc.Coupon.API.Client.V1.CouponAPIClient.Init(cvServiceRpc2);
#endregion

//CatCouponService
var rpcClient_CatCouponService = new RpcHttpClient(WebConfig.Service_CatCoupon);
rpcClient_CatCouponService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
Mc.CatCoupon.API.Client.CatCouponAPIClient.Init(rpcClient_CatCouponService);




var app = builder.Build();

app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true;
    options.EnableDoubleSlashHandler = DoubleSlashHandlerType.ALL; // 启用URL中多斜杠问题兼容，默认不启用
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "Default",
    pattern: "{mid}/{controller}/{action}/{id?}",
    defaults: new { controller = "MyCoupon", action = "Index" },
    constraints: new { mid = @"[\d]*" }
   );
app.Run();
