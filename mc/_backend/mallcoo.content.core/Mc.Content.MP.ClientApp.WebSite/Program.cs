using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.MP;
using Mallcoo.Extensions.Configuration.K8S;
using Mc.Content.Entity;
using Mc.Content.MP.ClientApp.WebSite;
using Mc.Content.MP.WebSite;
using Mc.Content.MP.WebSite.Filters;
using Mc.Content.MP.WebSite.Util;
using Microsoft.Extensions.FileProviders;
using Newtonsoft.Json;

var builder = WebApplication.CreateBuilder(args);
builder.InitCustomConfiguration();
// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews(options =>
{
    //options.Filters.Add<CustomExceptionFilter>();
}).AddRazorRuntimeCompilation().AddNewtonsoftJson(option =>
{

    option.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    option.SerializerSettings.DateFormatString = "yyyy/MM/dd HH:mm:ss";
})
  .AddTextFormatters();

builder.Services.AddCors(cor =>
{
    var cors = WebConfig.CorsUrls.Split(",");
    cor.AddPolicy("Cors", policy =>
    {
        policy.WithOrigins(cors.ToArray())
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});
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
app.UseRouting();

app.UseCors("Cors");
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Article}/{action=List}/{id?}");

app.MapControllerRoute(
  name: "Default",
  pattern: "{controller=Home}/{action=Index}/{id?}",
    defaults: new { controller = "Home", action = "Index" }
    );

app.Run();
