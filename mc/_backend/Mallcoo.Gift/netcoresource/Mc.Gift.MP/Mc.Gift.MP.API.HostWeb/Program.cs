using Mallcoo.AspNetCore.Converters;
using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.MP;
using Mc.Gift.BaseRepository;
using Mc.Gift.MP.API.HostWeb.App_Start;
using Mc.Gift.MP.Service;
using Mc.Gift.Repository;
using Mc.Redeem.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
// 【必须】启用猫酷基础依赖
builder.ConfigureMallcooMPHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    options.AllowSynchronousIO = true; // 兼容旧版组件中同步读取Request Body问题
    options.MPAuthServiceClientUri = builder.Configuration.GetSection("Service_MPAuth").Get<string>(); // MP后台用户授权地址
    options.EnableThreadPoolInfoLog = true; // 启用线程日志（日志间隔时间为WriteThreadPoolInfoInMilliseconds）
    options.NewtonsoftJsonDateTimeFormat = "yyyy-MM-dd HH:mm:ss";
    options.EnableTracing = true; // 启用Tracing日志组件，默认启用
    options.SectionNameForTracing = "Tracing"; // tracing配置名称，默认“Tracing”
    options.EnableTracingFilter = false;
});

var service = builder.Services;
service.AddSingleton<Mc.Gift.MP.Service.Gift.GiftRiskRuleWriteLock>(_ =>
    new Mc.Gift.MP.Service.Gift.GiftRiskRuleWriteLock(
        Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Cache_Custom"],
        Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Cache_Custom_DB"]));


//依赖注入
service.AddHttpClient().AddBasicServices().AddControllers()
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
    .AddTextFormatters();


//初始化数据库配置信息
DBConfigHelp.Init(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MongoDB_SP_Gift"]);

#region 初始化客户端
ServiceConfig.Init();
#endregion
#region  设置跨域策略
service.AddCors(options =>
 {
     options.AddPolicy(name: "MallCooCors",
         builder =>
         {
             builder.WithOrigins("https://*.mallcoo.cn")
                   .SetIsOriginAllowedToAllowWildcardSubdomains() // 允许子域 // 允许特定的域名
                    .AllowAnyMethod() // 允许任何HTTP方法
                    .AllowAnyHeader() .AllowCredentials(); // 允许任何头信息
         });
 });
#endregion
var app = builder.Build();

app.Use(async (context, next) =>
{

    await next(context);
});
// 【必须】使用猫酷基础依赖
app.UseMallcooMPHandler(options =>
{
    options.EnableBuffering = true; // 支持多次读取Request Body问题

});
app.UseStaticFiles();
app.UseRouting();
app.UseCors();
app.MapControllers();

app.Run();