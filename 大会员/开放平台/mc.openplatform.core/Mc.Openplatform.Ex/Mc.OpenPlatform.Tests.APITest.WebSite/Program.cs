using Google.Protobuf.WellKnownTypes;
using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mobile.Web;
using Mc.OpenPlatform.Tests.APITest.WebSite;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true;
    options.EnableModelBindFromBodyOrForm = true;
    options.EnableTracing = false;
    options.EnableTracingFilter = false;
});
builder.Services.AddControllersWithViews(options => { 
 options.SuppressAsyncSuffixInActionNames=false;
}).AddNewtonsoftJson(option =>
{
    option.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    option.SerializerSettings.ContractResolver = new DefaultContractResolver();
    option.SerializerSettings.DateFormatString = "yyyy'-'MM'-'dd' 'HH':'mm':'ss";
})
  .AddTextFormatters();
WebConfig.Init();
var app = builder.Build();
app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true;
    options.EnableFileAuthRedirect = true;
});
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "Default",
    pattern: "{controller=Home}/{action=Index}",
     defaults: new { controller = "Home", action = "Index" }
     );

app.Run();
