using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mobile.Api;
using Mc.Tuan.AllClientService;
using Mc.Tuan.API.Filters;
using Mc.Tuan.TaskLib;
using Mc.Tuan.TaskLib.RabbitMQ;
using Mc.Tuan.TaskLib.Storage.Mongo;
using Mc.Tuan.Util;
using Mc.Tuan.Util.Cache;
using Newtonsoft.Json;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Rpc.Tracing;

var builder = WebApplication.CreateBuilder(args);

// ����è���������
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true; // ������С��Ծ�߳��Լ���¼������־
    options.EnableModelBindFromBodyOrForm = true;

    options.EnableExceptionFilter = false; // ����ȫ�� CustomExceptionAttribute��Ĭ������
    options.InitMinThreads = Environment.ProcessorCount * 200;

});



builder.Services.AddControllers(options =>
{
    options.Filters.Add<McErrorFilterAttribute>();
}).ConfigureApiBehaviorOptions(options =>
{
    // WARNING!!! ���ݾɰ棨��ʹ��Model����У�飩���磺���������ö��ֵ�����ڣ���᷵��400����
    options.SuppressModelStateInvalidFilter = true;
})
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
        //options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
        options.SerializerSettings.ContractResolver = new Newtonsoft.Json.Serialization.DefaultContractResolver();//json�ַ�����Сдԭ�����
        // ��ֵ����
        options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    })
    .AddTextFormatters();


var services = builder.Services;
services.AddControllers(options =>
{
    options.Filters.Add<GlobalExceptionFilter>();
});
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


builder.Services.AddSingleton<TaskCenter, TaskCenter>();

GlobalAppContext.ServiceProvider = services.BuildServiceProvider();
GlobalAppContext.ServicesCollection = services;

//��ʼ��
var taskBoot = GlobalAppContext.ServiceProvider.GetRequiredService<TaskBoot>();
taskBoot.Start();

TradeCache.Init(new TradeCacheConfig() { Region = "tuan" });

var configContainer = configuration.Get<GlobalConfigContainer>();

//��ʼ������
GlobalConfigContainerUtil.Init(configContainer);


#region �ͻ��˳�ʼ��



// �û�����
var userRpc = new RpcHttpClient(configuration.GetValue<string>("Service_User"),timeout: 5000);
userRpc.RegistTracing(configuration.GetValue<string>("Tracing:SystemID"), configuration.GetValue<string>("Tracing:SystemName"), configuration.GetValue<string>("Tracing:Environment"));
Mc.ClientUser.Service.Client.APIClient.Init(userRpc);

// ֧������
var payRpc = new RpcHttpClient(configuration.GetValue<string>("Service_PayCenter"));
payRpc.RegistTracing(configuration.GetValue<string>("Tracing:SystemID"), configuration.GetValue<string>("Tracing:SystemName"), configuration.GetValue<string>("Tracing:Environment"));
Mc.PayCenter.Client.PayService.Init(payRpc);

var commonRpc = new RpcHttpClient(configuration.GetValue<string>("Service_Common"));
commonRpc.RegistTracing(configuration.GetValue<string>("Tracing:SystemID"), configuration.GetValue<string>("Tracing:SystemName"), configuration.GetValue<string>("Tracing:Environment"));
Mc.Common.Service.Client.CommonServiceClient.Init(commonRpc);


var msgRpc = new RpcHttpClient(configuration.GetValue<string>("Service_MsgCenter"));
msgRpc.RegistTracing(configuration.GetValue<string>("Tracing:SystemID"), configuration.GetValue<string>("Tracing:SystemName"), configuration.GetValue<string>("Tracing:Environment"));
Mc.MessageCenter.Client.Std.TemplateMessageService.Init(msgRpc);

var couponRpc2 = new RpcHttpClient(configuration.GetValue<string>("Service_Coupon_v2"));
couponRpc2.RegistTracing(configuration.GetValue<string>("Tracing:SystemID"), configuration.GetValue<string>("Tracing:SystemName"), configuration.GetValue<string>("Tracing:Environment"));
Mc.Coupon.API.Client.V1.CouponAPIClient.Init(couponRpc2);

var memberRpc = new RpcHttpClient(configuration.GetValue<string>("Service_Member"));
memberRpc.RegistTracing(configuration.GetValue<string>("Tracing:SystemID"), configuration.GetValue<string>("Tracing:SystemName"), configuration.GetValue<string>("Tracing:Environment"));
Mc.MemberPro.Service.Client.APIClient.Init(memberRpc);

var marketingRpc = new RpcHttpClient(configuration.GetValue<string>("Service_Market"));
marketingRpc.RegistTracing(configuration.GetValue<string>("Tracing:SystemID"), configuration.GetValue<string>("Tracing:SystemName"), configuration.GetValue<string>("Tracing:Environment"));
Mc.Market.Client.McMarketServiceClient.Init(marketingRpc);
#endregion


builder.Services.AddCors(cor =>
{
    var cors = configuration.GetValue<string>("CorsUrls").Split(","); // Mc.Mall.ClientApp.API.HostCore.Util.WebConfig.CorsUrls.Split(",");
    cor.AddPolicy("Cors", policy =>
    {
        policy.WithOrigins(cors.ToArray())
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});


var app = builder.Build();

app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true;
    options.EnableCors = true;
});
app.UseRouting();
app.UseCors("Cors");
app.UseAuthorization();

app.MapControllers();

app.Run();

