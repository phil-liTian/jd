using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mobile.Web;
using Mc.Mobile.WebSite.Util;
using Mc.Park.ClientApp.WebSite;
using Mc.Park.ClientApp.WebSite.Filters;
using Mc.Park.ClientApp.WebSite.Middleware;
using Newtonsoft.Json;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddSystemWebAdapters();

builder.Services.AddControllersWithViews(options =>
{
    //options.Filters.Add<IsLoginAttribute>();
    //options.Filters.Add<NeedCheckLoginAttribute>();
    //options.Filters.Add<WXOCheckAttribute>();
}).AddNewtonsoftJson(option =>
{
    option.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    option.SerializerSettings.DateFormatString = "yyyy'-'MM'-'dd' 'HH':'mm':'ss";
})
  .AddTextFormatters();
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true;
    options.AllowSynchronousIO = true;
    options.EnableCors = true;
    options.EnableModelBindFromBodyOrForm = true;
    options.EnableExceptionFilter = false;
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
ServiceConfig.Init();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true;
    options.EnableFileAuthRedirect = true;

    options.EnableDoubleSlashHandler = Mallcoo.Extensions.Hosting.Enums.DoubleSlashHandlerType.ALL; 
});
app.MapWhen(context => !string.IsNullOrWhiteSpace(context.Request.Query["mid"]) && !Regex.IsMatch(context.Request.Query["mid"], @"^\d+$"), appBuilder =>
{
    appBuilder.UseMiddleware<MidFixedMiddleware>();
});
app.MapWhen(context => Regex.IsMatch(context.Request.Path.ToString(), "MP_verify_{*}.txt"), appBuilder =>
{
    appBuilder.UseMiddleware<MpVerifyMiddleware>();
});
app.MapWhen(context => Regex.IsMatch(context.Request.Path.ToString(), @"^.*_.*$") && (!string.IsNullOrWhiteSpace(context.Request.Path.ToString()) && !context.Request.Path.ToString().Contains(".png")), appBuilder =>
{
    appBuilder.UseMiddleware<UndLineFixedMiddleware>();
});
//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Error/Error");
//    app.UseHsts();
//}
app.UseStaticFiles();

app.UseRouting();

app.UseSwagger();
app.UseSwaggerUI();
app.UseSystemWebAdapters();
app.UseAuthorization();

app.MapControllerRoute(
    name: "Invoke",
    pattern: "Test/{action}",
    defaults: new { controller = "Test", action = "Invoke" }
    );
app.MapControllerRoute(
  name: "Default",
  pattern: "{mid}/{controller=Home}/{action=Index}/{id?}",
    defaults: new { controller = "Home", action = "Index" }
    );

//app.UseExceptionHandler(appError =>
//{
//    appError.Run(async context =>
//    {
//        var cookies = string.Join("; ", context.Request.Cookies.Keys.Select(x => $"{x}: {context.Request.Cookies[x]}"));
//        Mallcoo.Extensions.NLogFactory.Instance.Error($"UseExceptionHandler:{context.Request.Path.ToString()}:{cookies}");

//        // 全局异常后，跳转到500页面
//        var newRequestUri = $"{BasicWebConfig.SiteDomain_Home + "500.html"}";
//        context.Response.Redirect(newRequestUri);

//    });
//});
app.UseHsts();

app.Run();
