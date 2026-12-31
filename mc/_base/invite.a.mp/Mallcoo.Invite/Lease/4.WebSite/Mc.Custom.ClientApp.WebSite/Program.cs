using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mobile.Web;
using Mallcoo.Extensions.Hosting.Enums;
using Mc.Custom.ClientApp.WebSite.Util;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    options.AllowSynchronousIO = true; // 兼容旧版组件中同步读取Request Body问题
    options.EnableThreadPoolInfoLog = false; // 启用线程日志（日志间隔时间为WriteThreadPoolInfoInMilliseconds）
    options.EnableUserToken = true; // 启用Mc.Mobile.API.Util 中用户登录，默认启用
    options.SectionNameForUserToken = "UserTokenCache"; // UserToken配置Key名称(默认"UserTokenCache")
    options.EnableGlobalFilter = false;
});

    builder.Services.AddControllersWithViews(options => {
        options.Filters.Add<CustomGlobalConfigAttribute>();
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        options.SuppressModelStateInvalidFilter = true;
    })
    .AddTextFormatters();
var app = builder.Build();

app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true;
    options.EnableDoubleSlashHandler = DoubleSlashHandlerType.ALL; // 启用URL中多斜杠问题兼容，默认不启用
    options.EnableFileAuthRedirect = true;
    options.FileAuthRedirectHost = app.Configuration.GetValue<string>("FileAuthRedirectHost");
});
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "Common",
    pattern: "{controller}/{action}",
    defaults: new { controller = "lease", action = "index" }
);

app.MapControllerRoute(
    name: "Default",
    pattern: "{mid}/{controller}/{action}/{id?}",
    defaults: new { controller = "lease", action = "index" },
    constraints: new { mid = @"^\d*$" }
);
app.Run();