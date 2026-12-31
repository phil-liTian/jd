using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mobile.Api;
using Mc.Tuan.AllClientService;
using Mc.Tuan.Service;
using Mc.Tuan.Service.Host.Filters;
using Mc.Tuan.TaskLib;
using Mc.Tuan.TaskLib.RabbitMQ;
using Mc.Tuan.TaskLib.Storage.Mongo;
using Mc.Tuan.Util;
using Mc.Tuan.Util.Cache;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;

var builder = WebApplication.CreateBuilder(args);


// 启用猫酷基础依赖
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    options.EnableModelBindFromBodyOrForm = true;
    options.EnableGlobalFilter = false; // 启用全局 GlobalConfigAttribute，默认启用
    options.EnableExceptionFilter = false; // 启用全局 CustomExceptionAttribute，默认启用

});

builder.Services.AddControllers(options =>
{
    options.Filters.Add<McErrorFilterAttribute>();
}).ConfigureApiBehaviorOptions(options =>
{
    // WARNING!!! 兼容旧版（不使用Model参数校验）（如：请求参数中枚举值不存在，则会返回400错误）
    options.SuppressModelStateInvalidFilter = true;
})
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
        //options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
        options.SerializerSettings.ContractResolver = new Newtonsoft.Json.Serialization.DefaultContractResolver();//json字符串大小写原样输出
        // 空值处理
        options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    })
    .AddTextFormatters();


var services = builder.Services;
services.AddSingleton(services);
var configuration = builder.Configuration;
IOCRegister.InitIOCRegister(services, configuration);

builder.Services.AddSingleton<IDistributedCache, RedisDistributedCache>();
builder.Services.AddSingleton<TaskBoot, TaskBoot>();
builder.Services.AddSingleton<TaskCenter, TaskCenter>();
builder.Services.AddSingleton<TaskRepository, TaskRepository>();

builder.Services.AddSingleton<MQTaskStorage, MQTaskStorage>();
builder.Services.AddSingleton<ClientUserService, ClientUserService>();
builder.Services.AddSingleton<CouponService, CouponService>();
builder.Services.AddSingleton<MallService, MallService>();

builder.Services.AddSingleton<MessageCenterService, MessageCenterService>();
builder.Services.AddSingleton<PmsService, PmsService>();

GlobalAppContext.ServiceProvider = services.BuildServiceProvider();
GlobalAppContext.ServicesCollection = services;

GlobalAppContext.ServicesCollection = services;

//初始化
var taskBoot = GlobalAppContext.ServiceProvider.GetRequiredService<TaskBoot>();
taskBoot.Start();

TradeCache.Init(new TradeCacheConfig() { Region = "tuan" });

var configContainer = configuration.Get<GlobalConfigContainer>();

//初始化配置
GlobalConfigContainerUtil.Init(configContainer);


#region 客户端初始化

// 用户中心
var userRpc = new RpcHttpClient(configuration.GetValue<string>("Service_User"));
userRpc.RegistTracing(configuration.GetValue<string>("Tracing:SystemID"), configuration.GetValue<string>("Tracing:SystemName"), configuration.GetValue<string>("Tracing:Environment"));
Mc.ClientUser.Service.Client.APIClient.Init(userRpc);

// 支付中心
var payRpc = new RpcHttpClient(configuration.GetValue<string>("Service_PayCenter"));
payRpc.RegistTracing(configuration.GetValue<string>("Tracing:SystemID"), configuration.GetValue<string>("Tracing:SystemName"), configuration.GetValue<string>("Tracing:Environment"));
Mc.PayCenter.Client.PayService.Init(payRpc);


var couponRpc2 = new RpcHttpClient(configuration.GetValue<string>("Service_Coupon_v2"));
couponRpc2.RegistTracing(configuration.GetValue<string>("Tracing:SystemID"), configuration.GetValue<string>("Tracing:SystemName"), configuration.GetValue<string>("Tracing:Environment"));
Mc.Coupon.API.Client.V1.CouponAPIClient.Init(couponRpc2);


var marketingRpc = new RpcHttpClient(configuration.GetValue<string>("Service_Market"));
marketingRpc.RegistTracing(configuration.GetValue<string>("Tracing:SystemID"), configuration.GetValue<string>("Tracing:SystemName"), configuration.GetValue<string>("Tracing:Environment"));
Mc.Market.Client.McMarketServiceClient.Init(marketingRpc);

Mc.Tuan.AllClientService.RMQ.TuanRabbitMQClient.Init(configuration.GetValue<string>("RabbitMq_Connection_String"));


OrderRefundService orderRefundService = new OrderRefundService();

orderRefundService.DoOrderShareRefundHandle("TG01752651859443876011");

#endregion


services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Mc Tuan Service", Version = "v1" });

    //不加这个，swagger显示页面可能会报错，主要是旧版的路由重复问题
    c.CustomSchemaIds(t => t.FullName);
});

var app = builder.Build();

app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true;
    options.EnableCors = true;
});
app.UseRouting();
app.UseAuthorization();

app.MapControllers();

app.Run();




