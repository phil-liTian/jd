using Mallcoo.AspNetCore.Converters;
using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mobile.Api;
using Mallcoo.ClientUser.WebApi.RiskCenter;
using Mallcoo.ClientUser.WebApi.TDIdentify;
using Mallcoo.Liteapp.Intercept.Filter;
using Mc.ClientUser.API;
using Mc.ClientUser.API.HostCore;
using Mc.ClientUser.Service.HostWeb.Filters;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
// 启用猫酷基础依赖
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    options.InitMinThreads = 200 * Environment.ProcessorCount;
    options.EnableModelBindFromBodyOrForm = true;
    // options.EnableThreadPoolInfoLog= true; // 启用线程日志（日志间隔时间为WriteThreadPoolInfoInMilliseconds）
    options.AllowSynchronousIO = true; // 兼容旧版组件中同步读取Request Body问题，不建议
    // options.EnableTracing= true; // 启用Tracing日志组件，默认启用
    // options.SectionNameForTracing = ""; // tracing配置名称，默认“Tracing”
    // options.EnableTracingFilter = true; // 启用全局 TracingFilter，默认启用
    // options.EnableGlobalFilter = true; // 启用全局 GlobalConfigAttribute，默认启用
    // options.EnableExceptionFilter = true; // 启用全局 CustomExceptionAttribute，默认启用
    // options.EnableUserToken = true; // 启用Mc.Mobile.API.Util 中用户登录，默认启用
    // options.SectionNameForUserToken = ""; // UserToken配置Key名称(默认"UserTokenCache")
    // options.EnableCors = false; // 启用跨域配置，默认不启用（需要在UseMallcooMvcHandler中添加启用使用）
});
builder.Services.AddSystemWebAdapters();
builder.Services.AddHttpForwarder();

// Add services to the container.

builder.Services.AddControllers(options =>
    {
        options.SuppressAsyncSuffixInActionNames = false;
        
        options.Filters.Add<CustomExceptionAttribute>();
        options.Filters.Add<GlobalExceptionAttribute>();
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        // WARNING!!! 兼容旧版（不使用Model参数校验）（如：请求参数中枚举值不存在，则会返回400错误）
        options.SuppressModelStateInvalidFilter = true;
    })
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.Converters.Add(new CustomNumbericDefaultValueConverter());
        // 修改时间的序列化方式
        options.SerializerSettings.Converters.Add(new IsoDateTimeConverter() { DateTimeFormat = "yyyy/MM/dd HH:mm:ss" });
        options.SerializerSettings.ContractResolver = new DefaultContractResolver();
        options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    })
    .AddTextFormatters();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Mallcoo ClientUser Center Web Api", Version = "v1" });

    //不加这个，swagger显示页面可能会报错，主要是旧版的路由重复问题
    c.CustomSchemaIds(t => t.FullName);
});
builder.Services.InitGlobalService();
builder.Services.AddRepositoryContainer();
ServiceConfig.Init();

//PMS的Apollo组件初始化
ApolloLoader.Init();

TDIdentifyUtil.AddHttpContextAccessor(builder.Services.BuildServiceProvider().GetService<IHttpContextAccessor>());

GetIPUtil.AddHttpContextAccessor(builder.Services.BuildServiceProvider().GetService<IHttpContextAccessor>());

RiskDispositionService.AddHttpContextAccessor(builder.Services.BuildServiceProvider().GetService<IHttpContextAccessor>());

InterceptManager.Init();
InterceptConstant.GroupName = "userapi";
InterceptConstant.MALL_ID_NAME = "MallID";

var app = builder.Build();

// 使用猫酷基础依赖
app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true; // 支持多次读取Request Body问题
    // options.EnableCors = false; // 启用跨域配置，默认不启用（需要在ConfigureMallcooMvcHosting中添加启用）
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();

app.UseAuthorization();
app.UseSystemWebAdapters();

app.MapControllers();
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute("DefaultApi", "{controller}/{action}/{id?}");
    endpoints.MapControllerRoute("AutoTest", "AutoTest/{controller}/{action}/{id?}");
});
//app.MapForwarder("/{**catch-all}", app.Configuration["ProxyTo"]).Add(static builder => ((RouteEndpointBuilder)builder).Order = int.MaxValue);

app.Run();
