using Mallcoo.AspNetCore.MP;
using Mc.ClientUser.MP.HostApi;
using Mc.ClientUser.MP.HostApi.Filters;
using Mc.ClientUser.MP.Business;
using Mc.ClientUser.ESRepository;
using Microsoft.Extensions.WebEncoders;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using System.Text;
using Mallcoo.AspNetCore.Tracing;
using Mallcoo.AspNetCore.Tracing.Filters;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
{
    options.Filters.Add<TracingAttribute>();
});
builder.ConfigureMallcooTracing("Tracing"); // appsettings.json配置

builder.Services.AddControllers(options =>
{
    options.Filters.Add<MPCustomExceptionAttribute>();
});
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "User MPAPI", Version = "v1" });

    //不加这个，swagger显示页面可能会报错，主要是旧版的路由重复问题
    c.CustomSchemaIds(t => t.FullName);
});

// 启用猫酷基础依赖
builder.ConfigureMallcooMPHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    options.AllowSynchronousIO = true; // 兼容旧版组件中同步读取Request Body问题
    options.MPAuthServiceClientUri = builder.Configuration.GetSection("SiteDomain_CMSAuthService").Get<string>(); // MP后台用户授权地址
});
builder.Services.AddCors(options => options.AddPolicy("Cors", policy => policy
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowAnyOrigin()));

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

builder.Services.Configure<WebEncoderOptions>(options =>
{
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All);
});

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
builder.Services.AddESRepository();
builder.Services.AddBuisinessAndRepositoryContainer();
GlobalService.Init();
Mc.MultiMedia.OSS.Client.Core.PubUtil.AddHttpContextAccessor(builder.Services.BuildServiceProvider().GetService<IHttpContextAccessor>());

var app = builder.Build();
// 使用猫酷基础依赖
app.UseMallcooMPHandler(options =>
{
    options.EnableBuffering = true; // 支持多次读取Request Body问题

});
if (app.Environment.IsDevelopment())
{
    app.UseHsts();
    app.UseHttpsRedirection();

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();

app.UseRouting();
// 对 UseCors 的调用必须放在 UseRouting 之后，但在 UseAuthorization 之前。
// "Cors"为策略名称，与services.AddCors中的策略名称匹配
app.UseCors("Cors");
app.UseAuthorization();
app.UseSystemWebAdapters();

//app.MapControllerRoute(
//    name: "DefaultApi",
//    pattern: "api/{controller}/{id?}",
//    defaults: new {  }
//);
app.MapControllerRoute(
    name: "Default",
    pattern: "{controller}/{action}/{id?}",
    defaults: new { controller = "Member", action = "MallMemberList"});

app.MapDefaultControllerRoute();

app.Run();

public partial class Program { }
