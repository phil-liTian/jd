
using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mobile.Api;
using Mallcoo.LiteApp.API.HostCore.Core;
using Mallcoo.LiteApp.API.HostCore.Filters;
using Mallcoo.LiteApp.API.HostWeb.Core;
using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Cache;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Raven.Rpc.HttpProtocol;

var builder = WebApplication.CreateBuilder(args);




// 启用猫酷基础依赖
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志

    // options.EnableThreadPoolInfoLog= true; // 启用线程日志（日志间隔时间为WriteThreadPoolInfoInMilliseconds）
     options.AllowSynchronousIO= true; // 兼容旧版组件中同步读取Request Body问题，不建议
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

builder.Services.InitIOCRegister(builder.Configuration);

WebConfig.Init();

builder.Services.AddHttpClient();
builder.Services.AddSingleton<IDistributedCache, RedisDistributedCache>();

GlobalAppContext.ServiceProvider = builder.Services.BuildServiceProvider();




builder.Services.AddControllers(options =>
{
    options.Filters.Add<ExceptionFilterAttibute>();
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

//开放平台服务
Mc.OPService.Client.APIClient.Init(new RpcHttpClient(configuration.GetValue<string>("Service_OpenService")));

//开放平台服务
Mallcoo.LiteApp.Manager.LiteApp2.LiteApp2ServiceClient.Init(new RpcHttpClient(WebConfig.Service_LiteApp2Service));

#endregion






var app = builder.Build();

// 使用猫酷基础依赖
app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true; // 支持多次读取Request Body问题
                                    // options.EnableCors = false; // 启用跨域配置，默认不启用（需要在ConfigureMallcooMvcHosting中添加启用）

});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();

    app.UseAuthorization();
app.MapControllers();

app.Run();