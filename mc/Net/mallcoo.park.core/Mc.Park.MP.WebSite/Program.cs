using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.MP;
using Mallcoo.AspNetCore.Mvc;
using Mc.Park.Entity;
using Mc.Park.MP.WebSite;
using Mc.Park.MP.WebSite.Filter;
using Microsoft.AspNetCore.Http.Features;
using Newtonsoft.Json;
using Raven.Serializer.WithNewtonsoft;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<CustomExceptionFilter>();
}).AddNewtonsoftJson(option =>
{
    
    option.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    option.SerializerSettings.DateFormatString = "yyyy/MM/dd HH:mm:ss";
})
  .AddTextFormatters();
builder.ConfigureMallcooMPHosting(options =>
{
    options.EnableMinThreads = true;
    options.AllowSynchronousIO = true;
    options.MPAuthServiceClientUri = builder.Configuration.GetSection("SiteDomain_CMSAuthService").Get<string>();
    options.EnableModelBindFromBodyOrForm = true;
});
builder.Services.Configure<FormOptions>(options =>
{
    options.ValueCountLimit = 16384;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddServices(builder.Configuration);
ServiceConfig.Init();

builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

var app = builder.Build();
RepositoryContainer.SetServiceProvider(app.Services);
app.UseMallcooMPHandler(options =>
{
     options.EnableBuffering = true; // 支持多次读取Request Body问题

});
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();


app.MapControllerRoute(
  name: "Default",
  pattern: "{controller=Home}/{action=Index}/{id?}",
    defaults: new { controller = "Home", action = "Index" }
    );

app.Run();

