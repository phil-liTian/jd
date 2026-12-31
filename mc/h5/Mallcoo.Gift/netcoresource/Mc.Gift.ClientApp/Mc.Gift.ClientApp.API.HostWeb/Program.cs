using Mallcoo.AspNetCore.Converters;
using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mobile.Api;
using Mallcoo.Extensions.Hosting;
using Mc.Gift.ClientApp.API.HostCore.Config;
using Mc.Gift.ClientApp.API.HostCore.Util;
using Mc.Gift.ClientApp.Service;
using Mc.Gift.Repository;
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
    options.EnableThreadPoolInfoLog = false; // 启用线程日志（日志间隔时间为WriteThreadPoolInfoInMilliseconds）
    options.EnableTracing = true; // 启用Tracing日志组件，默认启用
    options.SectionNameForTracing = "Tracing"; // tracing配置名称，默认“Tracing”
    options.EnableTracingFilter = true; // 启用全局 TracingFilter，默认启用
    options.EnableGlobalFilter = true; // 启用全局 GlobalConfigAttribute，默认启用
    options.EnableExceptionFilter = true; // 启用全局 CustomExceptionAttribute，默认启用
    options.EnableUserToken = true; // 启用Mc.Mobile.API.Util 中用户登录，默认启用
    options.SectionNameForUserToken = "UserTokenCache"; // UserToken配置Key名称(默认"UserTokenCache")
});
var services = builder.Services;
Config.Init();
services.AddHttpClient();
// 【可选】扩展内容
services.AddBasicRepositories().AddRedeemBasicRepositories().AddBasicServices().AddControllers(options =>
{
    options.SuppressAsyncSuffixInActionNames = false;
}
)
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
Mc.MessageCenter.Client.Std.ServiceExtensions.AddTemplateMessageService(services, new Raven.Rpc.HttpProtocol.RpcHttpClient(System.Configuration.ConfigurationManager.AppSettings["MessageCenterService"]));
ServiceConfig.Init();

var app = builder.Build();

// 使用猫酷基础依赖
app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true;
    options.CustomExceptionOptions = CustomExceptionOptions.Of<object>(ex => new
    {
        m = -1,
        e = "未知的异常"
    });
});


app.UseRouting();

//app.UseAuthorization();
app.MapControllers();

app.Run();