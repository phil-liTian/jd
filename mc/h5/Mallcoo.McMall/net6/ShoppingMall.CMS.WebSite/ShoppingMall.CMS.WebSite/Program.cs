using Mallcoo.AspNetCore.Converters;
using Mallcoo.AspNetCore.MP;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.Extensions.WebEncoders;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;
using ShoppingMall.CMS.WebSite;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using Mallcoo.AspNetCore.Formatter;
using Microsoft.AspNetCore.Http.Features;
using ShoppingMall.Web.Util;

var builder = WebApplication.CreateBuilder(args);

// 配置表单选项
builder.Services.Configure<FormOptions>(options =>
{
    options.ValueCountLimit = 3072; // 将表单字段数量限制增加到2048
});



builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    // 【可选】WARNING!!! 兼容旧版（不使用Model参数校验）（如：请求参数中枚举值不存在，则会返回400错误）
    options.SuppressModelStateInvalidFilter = true;
})
.AddNewtonsoftJson(options =>
{
    // 启用null值和空字符串转换为值类型报错问题的Converter
    options.SerializerSettings.Converters.Add(new CustomNumbericDefaultValueConverterSpec());//一定要放在ConfigureMallcooMPHosting前面
    // 修改时间的序列化方式
    options.SerializerSettings.Converters.Add(new CustomDateTimeConverter("yyyy/MM/dd HH:mm:ss", "yyyy-MM-dd HH:mm:ss", "yyyy-MM-ddTHH:mm:ss"));
    options.SerializerSettings.ContractResolver = new DefaultContractResolver();
    options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
})
// 【可选】兼容text/plain和text/html的请求
.AddTextFormatters();
//builder.Services.AddSystemWebAdapters();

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
    .SetIsOriginAllowed(origin => true)
    .AllowCredentials()));

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

builder.Services.Configure<WebEncoderOptions>(options =>
{
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All);
});

builder.Services.Configure<RazorViewEngineOptions>(options =>
{
    //扩展视图查找路径
    options.ViewLocationFormats.Add("~/Views/BatchCustom/{1}/{0}" + RazorViewEngine.ViewExtension);
    options.ViewLocationFormats.Add("~/Views/Custom/{1}/{0}" + RazorViewEngine.ViewExtension);
    options.ViewLocationFormats.Add("~/Views/PCL/{1}/{0}" + RazorViewEngine.ViewExtension);
});


// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.InitGlobalService();

Mc.MultiMedia.OSS.Client.Core.PubUtil.AddHttpContextAccessor(builder.Services.BuildServiceProvider().GetService<IHttpContextAccessor>());


var app = builder.Build();
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
app.UseMallcooMPHandler(options =>
{
    options.EnableBuffering = true; // 支持多次读取Request Body问题

});

app.UseHttpsRedirection();
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}
app.UseStaticFiles();
app.UseRouting();
app.UseCors("Cors");

app.UseAuthorization();
app.UseSystemWebAdapters();
app.MapRazorPages();
app.MapControllerRoute(
    name: "Default",
    pattern: "{controller}/{action}/{id?}",
    defaults: new { controller = "Home", action = "Index" });
app.MapControllerRoute(
    name: "PCL",
    pattern: "PCL/{controller}/{action}/{id?}",
    defaults: new { controller = "PCLProduct", action = "Index" });

app.MapDefaultControllerRoute();

app.Run();
