using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mobile.Web;
using Mc.Content.ClientApp.WebSite;
using Mc.Content.Entity;
using Newtonsoft.Json;

var builder = WebApplication.CreateBuilder(args);


builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true;
    options.InitMinThreads = Environment.ProcessorCount * 200;
    options.AllowSynchronousIO = true;
    options.EnableCors = true;
    options.EnableModelBindFromBodyOrForm = true;
});
builder.Services.AddControllersWithViews()
  .AddNewtonsoftJson(option =>
  {
      option.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
      option.SerializerSettings.DateFormatString = "yyyy'-'MM'-'dd' 'HH':'mm':'ss";
  })
  .AddTextFormatters();

builder.Services.AddEndpointsApiExplorer();
var app = builder.Build();
ServiceConfig.Init();
RepositoryContainer.SetServiceProvider(app.Services);
app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true;
    options.EnableFileAuthRedirect = true;
    options.EnableWebOptimizer = WebConfig.IsAssetsCompress;
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error/Error");
}
app.UseMiddleware<CustomStaticFileMiddleware>();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
     name: "Test",
     pattern: "Test/{action}",
     defaults: new { controller = "Test", action = "Invoke" }
 );

app.MapControllerRoute(
    name: "Default",
    pattern: "{mid}/{controller=Category}/{action=list}/{id?}",
     defaults: new { controller = "Category", action = "list" }
     );
app.Run();

