using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.MP;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite;
using Mc.Mall.MP.WebSite.Filters;
using Mc.MultiMedia.OSS.Client.Core;
using Microsoft.Extensions.FileProviders;
using Newtonsoft.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<CustomExceptionFilter>();
}).AddNewtonsoftJson(option =>
{

    option.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    option.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
})
  .AddTextFormatters();
builder.ConfigureMallcooMPHosting(options =>
{
    options.EnableMinThreads = true;
    options.AllowSynchronousIO = true;
    options.MPAuthServiceClientUri = builder.Configuration.GetSection("SiteDomain_CMSAuthService").Get<string>();
    options.EnableModelBindFromBodyOrForm = true;
    options.EnableTracingFilter = true;
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddServices(builder.Configuration);
ServiceConfig.Init();

builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
var app = builder.Build();
RepositoryContainer.SetServiceProvider(app.Services);
app.UseMallcooMPHandler(options =>
{
    options.EnableBuffering = true;

});
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseStaticFiles();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(app.Environment.ContentRootPath, "Areas")),
    RequestPath = "/Areas"
});
//app.UseStaticFiles(new StaticFileOptions
//{
//    FileProvider = new PhysicalFileProvider(
//        Path.Combine(app.Environment.ContentRootPath, "html")),
//    RequestPath = "/html"
//});
//app.UseStaticFiles(new StaticFileOptions
//{
//    FileProvider = new PhysicalFileProvider(
//        Path.Combine(app.Environment.ContentRootPath, "htmlV2")),
//    RequestPath = "/htmlV2"
//});
//app.UseStaticFiles(new StaticFileOptions
//{
//    FileProvider = new PhysicalFileProvider(
//        Path.Combine(app.Environment.ContentRootPath, "Json")),
//    RequestPath = "/Json"
//});
//app.UseStaticFiles(new StaticFileOptions
//{
//    FileProvider = new PhysicalFileProvider(
//        Path.Combine(app.Environment.ContentRootPath, "JsonV2"))
//    { },
//    RequestPath = "/JsonV2"
//});
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=PQR}/{action=PQRSceneList}/{id?}");

app.MapControllerRoute(
  name: "Default",
  pattern: "{controller=Home}/{action=Index}/{id?}",
    defaults: new { controller = "Home", action = "Index" }
    );

app.Run();
