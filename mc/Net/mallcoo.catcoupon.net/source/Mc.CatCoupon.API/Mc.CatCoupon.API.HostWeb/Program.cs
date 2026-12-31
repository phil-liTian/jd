using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mobile.Api;
using Mc.CatCoupon.API.HostCore.Core;
using Mc.CatCoupon.API.HostCore.Filters;
using Mc.CatCoupon.Repository;
using Mc.CatCoupon.Util;
using Newtonsoft.Json;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true; 
    options.EnableModelBindFromBodyOrForm = true;
    options.EnableExceptionFilter = false; // 启用全局 CustomExceptionAttribute，默认启用
    options.InitMinThreads = Environment.ProcessorCount * 200;
    options.EnableGlobalFilter = false;

});


builder.Services.AddControllers(options =>
{
    options.Filters.Add<McExceptionFilterAttribute>();
}).ConfigureApiBehaviorOptions(options =>
{
    options.SuppressModelStateInvalidFilter = true;
})
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
        //options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
        options.SerializerSettings.ContractResolver = new Newtonsoft.Json.Serialization.DefaultContractResolver();
        options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    })
    .AddTextFormatters();


var services = builder.Services;
services.AddSingleton(services);
var configuration = builder.Configuration;
IOCRegister.InitIOCRegister(services, configuration);

GlobalAppContext.ServiceProvider = services.BuildServiceProvider();
GlobalAppContext.ServicesCollection = services;



var configContainer = configuration.Get<GlobalConfigContainer>();

GlobalConfigContainerUtil.Init(configContainer);
//初始化配置信息
WebConfig.Init();
DBConfigHelp.Init();



//初始化接口客户端
ServiceCoreConfig.InitShardServiceClient();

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
