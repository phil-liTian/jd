using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mobile.Api;
using Mc.PayCenter.Client;
using Mc.PayCenter.ClientApp.API;
using Mc.PayCenter.OffLineClient;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;

var builder = WebApplication.CreateBuilder(args);

// 启用猫酷基础依赖
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    options.EnableModelBindFromBodyOrForm = true;
    options.InitMinThreads = 200 * Environment.ProcessorCount;
});


var services = builder.Services;
builder.Services.AddSingleton(services);

var configuration = builder.Configuration;
var configContainer = configuration.Get<GlobalConfigContainer>();
//初始化配置
GlobalConfigContainerUtil.Init(configContainer);
builder.Services.AddSingleton<PayApplication>();
builder.Services.AddSingleton<IBusinessCircleServiceProxy, BusinessCircleServiceProxy>();
builder.Services.AddSingleton<IOfflineAccountServiceProxy, OfflineAccountServiceProxy>();
builder.Services.AddSingleton<IPayServiceProxy, PayServiceProxy>();
builder.Services.AddSingleton<IWithHoldingServiceProxy, WithHoldingServiceProxy>();

Mc.PayCenter.Util.ObjectFactory.Init(builder.Services);


builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    // WARNING!!! 兼容旧版（不使用Model参数校验）（如：请求参数中枚举值不存在，则会返回400错误）
    options.SuppressModelStateInvalidFilter = true;
})
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
        options.SerializerSettings.ContractResolver = new Newtonsoft.Json.Serialization.DefaultContractResolver();//json字符串大小写原样输出
        // 空值处理
        options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    })
    .AddTextFormatters();


builder.Services.AddEndpointsApiExplorer();




#region 客户端初始化


// 支付中心
var payServiceClient = new RpcHttpClient(configuration.GetValue<string>("PayCenterServer"));
payServiceClient.RegistTracing(configuration.GetValue<string>("Tracing:SystemID"), configuration.GetValue<string>("Tracing:SystemName"), configuration.GetValue<string>("Tracing:Environment"));
PayService.Init(payServiceClient);
Service.Init(payServiceClient);



var businessCircleRpc = new RpcHttpClient(configuration.GetValue<string>("BusinessCircleServer"));
businessCircleRpc.RegistTracing(configuration.GetValue<string>("Tracing:SystemID"), configuration.GetValue<string>("Tracing:SystemName"), configuration.GetValue<string>("Tracing:Environment"));
BusinessCircleService.Init(businessCircleRpc);

// 用户中心
var userconnectServer = new RpcHttpClient(configuration.GetValue<string>("UserConnectServer"));
userconnectServer.RegistTracing(configuration.GetValue<string>("Tracing:SystemID"), configuration.GetValue<string>("Tracing:SystemName"), configuration.GetValue<string>("Tracing:Environment"));
UserConnect.Client.UserConnectService.Init(userconnectServer);

var liteappService = new RpcHttpClient(configuration.GetValue<string>("LiteappServer"));
liteappService.RegistTracing(configuration.GetValue<string>("Tracing:SystemID"), configuration.GetValue<string>("Tracing:SystemName"), configuration.GetValue<string>("Tracing:Environment"));
Mallcoo.LiteApp.API.Client.Std.LiteAppServiceClient.Init(liteappService);



#endregion




var app = builder.Build();


app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true;
    options.EnableCors = true;
});

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllers();

app.MapControllerRoute(
    name: "AliPay",
    pattern: "AliPay/{action}",
    defaults: new { controller = "AliPay" }
    );

app.MapControllerRoute(
    name: "MpPay",
    pattern: "MpPay/{action}",
    defaults: new { controller = "MpPay" }
    );

app.MapControllerRoute(
    name: "WxPayNew",
    pattern: "WxPayNew/{action}/{sp}/{id}",
    defaults: new { controller = "WxPayNew" }
    );

app.MapControllerRoute(
    name: "InJoyPay",
    pattern: "InJoyPay/{action}/{id}/{version}",
    defaults: new { controller = "InJoyPay" }
    );



app.MapControllerRoute(
    name: "ConsumeData",
    pattern: "consumeData",
    defaults: new { controller = "MpPay", action = "ConsumeCallBack" }
    );

app.MapControllerRoute(
    name: "DefaultApi",
    pattern: "{controller}/{action}/{id?}"
     );
app.Run();
