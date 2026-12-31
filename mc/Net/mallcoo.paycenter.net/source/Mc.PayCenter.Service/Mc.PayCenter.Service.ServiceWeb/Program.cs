using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mobile.Api;
using Mc.PayCenter.ServerHost.Filters;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Cache;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Rpc.Tracing;
using Com.Ctrip.Framework.Apollo;

var builder = WebApplication.CreateBuilder(args);




// 启用猫酷基础依赖
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    options.InitMinThreads = 200 * Environment.ProcessorCount;
    // options.EnableThreadPoolInfoLog= true; // 启用线程日志（日志间隔时间为WriteThreadPoolInfoInMilliseconds）
    // options.AllowSynchronousIO= true; // 兼容旧版组件中同步读取Request Body问题，不建议
    // options.EnableTracing= true; // 启用Tracing日志组件，默认启用
    // options.SectionNameForTracing = ""; // tracing配置名称，默认“Tracing”
    // options.EnableTracingFilter = true; // 启用全局 TracingFilter，默认启用
    options.EnableGlobalFilter = false; // 启用全局 GlobalConfigAttribute，默认启用
     options.EnableExceptionFilter = false; // 启用全局 CustomExceptionAttribute，默认启用
    // options.EnableUserToken = true; // 启用Mc.Mobile.API.Util 中用户登录，默认启用
    // options.SectionNameForUserToken = ""; // UserToken配置Key名称(默认"UserTokenCache")
    // options.EnableCors = false; // 启用跨域配置，默认不启用（需要在UseMallcooMvcHandler中添加启用使用）
});


var services = builder.Services;
services.AddSingleton(services);
var configuration = builder.Configuration;
var configContainer = configuration.Get<GlobalConfigContainer>();
//初始化配置
GlobalConfigContainerUtil.Init(configContainer);

//services.AddSingleton<PaymentProviderFactory>();


builder.Services.InitIOCRegister(builder.Configuration);


TradeCache.Init(new TradeCacheConfig() { Region = "pay" });


builder.Services.AddControllers(options =>
{
    options.Filters.Add<McExceptionFilterAttribute>();
})
    .ConfigureApiBehaviorOptions(options =>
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



services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Mc Transfer API", Version = "v1" });

    //不加这个，swagger显示页面可能会报错，主要是旧版的路由重复问题
    c.CustomSchemaIds(t => t.FullName);
});






#region 客户端初始化

//用户中心服务
var userUrl = configuration.GetValue<string>("UserService");
var userService = new RpcHttpClient(userUrl, timeout: 3000);
userService.RegistTracing(configuration.GetValue<string>("Tracing:SystemID"), configuration.GetValue<string>("Tracing:SystemName"), configuration.GetValue<string>("Tracing:Environment"));
Mc.Consume.Service.Client.APIClient.Init(userService);
Mc.ClientUser.Service.Client.APIClient.Init(userService);

//商场服务
var mallService = new RpcHttpClient(configuration.GetValue<string>("MallService"));
mallService.RegistTracing(configuration.GetValue<string>("Tracing:SystemID"), configuration.GetValue<string>("Tracing:SystemName"), configuration.GetValue<string>("Tracing:Environment"));
Mc.Mall.Client.APIClient.Init(mallService);
//opService
var opService = new RpcHttpClient(configuration.GetValue<string>("OpService"));
Mc.OPService.Client.APIClient.Init(opService);

//发票中心注册tracing
var invoiceService = new RpcHttpClient(configuration.GetValue<string>("InvoiceCenterService"));
invoiceService.RegistTracing(configuration.GetValue<string>("Tracing:SystemID"), configuration.GetValue<string>("Tracing:SystemName"), configuration.GetValue<string>("Tracing:Environment"));
Mc.InvoiceCenter.Client.APIClient.Init(invoiceService);

//Channel pay servcie tracing
var channelPayService = new RpcHttpClient(configuration.GetValue<string>("ChannelPayService"));
channelPayService.RegistTracing(configuration.GetValue<string>("Tracing:SystemID"), configuration.GetValue<string>("Tracing:SystemName"), configuration.GetValue<string>("Tracing:Environment"));
Mc.PayCenter.SDK.ChannelPay.ChannelPayService.Init(channelPayService);
#endregion


// 添加 Apollo 配置源
builder.Configuration.AddApollo(builder.Configuration.GetSection("Apollo")).AddDefault();

var app = builder.Build();

// 使用猫酷基础依赖
app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true; // 支持多次读取Request Body问题
                                    // options.EnableCors = false; // 启用跨域配置，默认不启用（需要在ConfigureMallcooMvcHosting中添加启用）

});

//异常处理中间件
//app.UseMiddleware<ExceptionHandlingMiddleware>();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}




app.UseRouting();

//app.UseEndpoints(endpoints =>
//{
//    endpoints.MapControllerRoute(
//    name: "DefaultApi",
////template: "{controller=Home}/{action=Index}/{id?}");
//pattern: "{controller}/{action}",
//    defaults: new { id = RouteParameter.Optional });

//});

app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers(); // API才会用到
});

app.Run();
