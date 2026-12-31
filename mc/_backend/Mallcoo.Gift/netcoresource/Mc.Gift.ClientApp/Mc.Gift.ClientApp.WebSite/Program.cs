using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mobile.Web;
using Mallcoo.AspNetCore.Mvc;
using Mallcoo.AspNetCore.Tracing;
using Mallcoo.AspNetCore.Tracing.Filters;
using Mallcoo.Extensions.Hosting.Enums;
using Mc.Gift.ClientApp.WebSite.Util;
using Mc.Mobile.WebSite.Util;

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
    options.EnableUserToken = true; // 启用Mc.Mobile.API.Util 中用户登录，默认启用
    options.SectionNameForUserToken = "UserTokenCache"; // UserToken配置Key名称(默认"UserTokenCache")
});

var services = builder.Services;
services.AddLogging(builder =>
{
    builder.AddConsole(); // 添加控制台日志记录器
    builder.AddDebug(); // 添加调试日志记录器
    builder.AddEventSourceLogger();          // 您可以在这里添加更多的日志记录器
});
services.AddSingleton(services);
// 【可选】扩展内容
builder.Services.AddControllersWithViews()
    .ConfigureApiBehaviorOptions(options =>
    {
        // WARNING!!! 兼容旧版（不使用Model参数校验）（如：请求参数中枚举值不存在，则会返回400错误）
        options.SuppressModelStateInvalidFilter = true;
    })
    // 兼容text/plain和text/html的请求
    .AddTextFormatters();
var app = builder.Build();

app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true;
    options.EnableDoubleSlashHandler = DoubleSlashHandlerType.ALL; // 启用URL中多斜杠问题兼容，默认不启用
    options.EnableFileAuthRedirect = true;
});
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "Test",
    pattern: "Test/{action}",
    defaults: new { controller = "Test", action = "Invoke" }
);
app.MapAreaControllerRoute(
    name: "redeemCode",
    areaName: "RedeemCode",
    pattern: "{mid}/RedeemCode/{action}",
    defaults: new { controller = "RedeemCode", action = "Index" },
    constraints: new { mid = @"^\d*$" }
);
app.MapAreaControllerRoute(
    name: "gift",
    areaName: "Gift",
    pattern: "{mid}/{action}/{id?}",
    defaults: new { controller = "gift", action = "list" },
    constraints: new { mid = @"^\d*$" }
);
app.MapControllerRoute(
    name: "Error",
    pattern: "Error/{action}",
    defaults: new { controller = "Error", action = "Error" }
);
app.Run();