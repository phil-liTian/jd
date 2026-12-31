using Mallcoo.AspNetCore.Converters;
using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mobile.Api;
using Mc.Gift.ClientApp.Service;
using Mc.Gift.Repository;
using Mc.Gift.Service.API.Config;
using Mc.Gift.Service.API.Job;
using Mc.Gift.Service.API.Util;
using Mc.Redeem.Repository;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    options.AllowSynchronousIO = true; // 兼容旧版组件中同步读取Request Body问题
    options.EnableThreadPoolInfoLog = true; // 启用线程日志（日志间隔时间为WriteThreadPoolInfoInMilliseconds）
    options.EnableTracing = true; // 启用Tracing日志组件，默认启用
    options.SectionNameForTracing = "Tracing"; // tracing配置名称，默认“Tracing”
    options.EnableTracingFilter = true; // 启用全局 TracingFilter，默认启用
    options.EnableGlobalFilter = true; // 启用全局 GlobalConfigAttribute，默认启用
    options.EnableExceptionFilter = true; // 启用全局 CustomExceptionAttribute，默认启用
    options.EnableUserToken = false; // 启用Mc.Mobile.API.Util 中用户登录，默认启用
});
var services = builder.Services;
services.AddSingleton(services);
Config.Init();
services.AddHttpClient();
// 【可选】扩展内容
services.AddBasicRepositories().AddRedeemBasicRepositories().AddBasicServices().AddBasicJobs().AddControllers()
    .ConfigureApiBehaviorOptions(options =>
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
    .AddTextFormatters();
//消息中心1.0注入
Mc.MessageCenter.Client.Std.ServiceExtensions.AddTemplateMessageService(services, new Raven.Rpc.HttpProtocol.RpcHttpClient(System.Configuration.ConfigurationManager.AppSettings["MessageCenterService"]));
ServiceConfig.Init();

var app = builder.Build();

// 使用猫酷基础依赖
app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true; // 支持多次读取Request Body问题
                                    // options.EnableCors = false; // 启用跨域配置，默认不启用（需要在ConfigureMallcooMvcHosting中添加启用）

});

app.UseRouting();

//app.UseAuthorization();
app.MapControllers();

app.Run();