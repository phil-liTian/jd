using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.MP;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.MP.WebSite;
using Mc.OpenPlatform.MP.WebSite.App_Start;
using Mc.OpenPlatform.MP.WebSite.Filter;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<CustomExceptionFilter>();
    options.SuppressAsyncSuffixInActionNames = false;

}).AddNewtonsoftJson(option =>
{
    option.SerializerSettings.DateFormatString = "yyyy'-'MM'-'dd' 'HH':'mm':'ss";
})
  .AddTextFormatters();
builder.ConfigureMallcooMPHosting(options =>
{
    options.EnableMinThreads = true;
    options.AllowSynchronousIO = true;
    options.MPAuthServiceClientUri = builder.Configuration.GetSection("MPAuth_Service").Get<string>();
    options.EnableModelBindFromBodyOrForm = true;

});
builder.Services.Configure<FormOptions>(options =>
{
    options.ValueCountLimit = 16384; 
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = System.TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddServices(builder.Configuration);
ServiceConfig.Init();

var app = builder.Build();
RepositoryContainer.SetServiceProvider(app.Services);
app.UseMallcooMPHandler(options =>
{
    options.EnableBuffering = true; // ֧�ֶ�ζ�ȡRequest Body����

});
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error/Index");
    app.UseHsts();
}
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

app.UseAuthorization();
app.MapAreaControllerRoute(
    name: "areas",
   areaName: "API",
   pattern: "{API}/{controller}/{action}/{id?}"
    );
app.MapControllerRoute(
  name: "Default",
  pattern: "{controller=Developer}/{action=Index}/{id?}",
    defaults: new { controller = "Developer", action = "Index" }
    );

app.Run();

