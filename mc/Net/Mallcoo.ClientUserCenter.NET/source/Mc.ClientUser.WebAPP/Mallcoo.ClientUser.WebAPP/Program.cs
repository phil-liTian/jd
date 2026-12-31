using Mallcoo.AspNetCore.Mobile.Web;
using Mallcoo.ClientUser.WebAPP;
using Mallcoo.Extensions;
using Mc.ClientUser.WebAPP.Lib;
using Mc.ClientUser.WebAPP.Util;
using Mc.Mobile.WebSite.Util;
using Newtonsoft.Json;

var builder = WebApplication.CreateBuilder(args);
// 启用猫酷基础依赖
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    options.InitMinThreads = 100 * Environment.ProcessorCount;
    // options.EnableThreadPoolInfoLog= true; // 启用线程日志（日志间隔时间为WriteThreadPoolInfoInMilliseconds）
    options.AllowSynchronousIO = true; // 兼容旧版组件中同步读取Request Body问题，不建议
});
builder.Services.AddSystemWebAdapters();
builder.Services.AddReverseProxy().LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

// Add services to the container.
builder.Services.AddControllersWithViews()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.SuppressModelStateInvalidFilter = true;
    });

builder.Services.AddScoped<Business>();
builder.Services.AddScoped<CommonBusiness>();
builder.Services.AddCors(option => option.AddPolicy("Cors", policy => policy
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowAnyOrigin()));
builder.Services.InitGlobalService();

var app = builder.Build();
// 使用猫酷基础依赖
app.UseMallcooMvcHandler(options =>
{
    options.EnableHttpsInHeadersProtocol = true;
    options.EnableBuffering = true; // 支持多次读取Request Body问题
    // options.EnableCors = false; // 启用跨域配置，默认不启用（需要在ConfigureMallcooMvcHosting中添加启用）
     options.EnableWebOptimizer = true; // 启用 CSS 和 JavaScript 自动压缩，默认启用
     options.EnableFileAuthRedirect = true;
});
if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseStaticFiles();

app.UseRouting();
app.UseCors("Cors");
app.UseAuthorization();
app.UseSystemWebAdapters();

app.MapGet("/test/resource/cache", () => new
{
    CustomWebViewPage.ScriptFiles,
    CustomWebViewPage.StyleFiles
});

app.MapControllerRoute("DefaultUser", "{mid}/{action}/{id?}", defaults: new { Controller = "User" });
app.MapControllerRoute("Default", "{mid}/{controller=User}/{action=Center}/{id?}");

//app.MapDefaultControllerRoute();
app.MapReverseProxy();
//app.MapForwarder("/{**catch-all}", app.Configuration["ProxyTo"]).Add(static builder => ((RouteEndpointBuilder)builder).Order = int.MaxValue);

app.Run();
