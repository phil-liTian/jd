using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mobile.Web;
using Mc.OpenPlatform.ClientApp.WebSite;
using Mc.OpenPlatform.ClientApp.WebSite.Filters;
using Mc.OpenPlatform.Entity;
using Newtonsoft.Json;

var builder = WebApplication.CreateBuilder(args);


builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true;
    options.InitMinThreads = Environment.ProcessorCount * 200;
    options.AllowSynchronousIO = true;
    options.EnableCors = true;
    options.EnableModelBindFromBodyOrForm = true;
    options.EnableExceptionFilter = true;
});
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<ExceptionLogAttribute>();
})
  .AddNewtonsoftJson(option =>
  {
      option.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
      option.SerializerSettings.DateFormatString = "yyyy'-'MM'-'dd' 'HH':'mm':'ss";
  })
  .AddTextFormatters();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddServices(builder.Configuration);
var app = builder.Build();
RepositoryContainer.SetServiceProvider(app.Services);
app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true;
    options.EnableFileAuthRedirect = true;
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error/Index");
}

app.UseStaticFiles();

app.UseRouting();


app.UseAuthorization();

app.MapControllerRoute(
    name: "User_V1",
    pattern: "User/V1/{controller}/{action}/{id?}",
    defaults: new { action = "Index" },
    constraints: new { id = @"\d*" },
    dataTokens: new { area = "V1" } // 区分不同版本的路由
);

app.MapControllerRoute(
    name: "User_V2",
    pattern: "User/V2/{controller}/{action}/{id?}",
    defaults: new { action = "Index" },
    constraints: new { id = @"\d*" },
    dataTokens: new { area = "V2" } // 区分不同版本的路由
);

app.MapControllerRoute(
    name: "Default",
    pattern: "{controller=Home}/{action=OAuth}/{id?}",
     defaults: new { controller = "Home", action = "OAuth" }
     );
//app.MapControllerRoute(
//    name: "DefaultApi",
//    pattern: "api/{controller}/{id}"
//     );
app.Run();

