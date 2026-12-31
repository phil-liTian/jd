using Newtonsoft.Json.Serialization;
using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Converters;
using Mc.Content.Entity;
using Mallcoo.AspNetCore.Mobile.Api;
using Mc.Content.ClientApp.WebApi;

var builder = WebApplication.CreateBuilder(args);
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true;
    options.AllowSynchronousIO = true;
    options.EnableCors = true;
    options.EnableModelBindFromBodyOrForm = true;

});
builder.Services.AddControllers(o => o.SuppressAsyncSuffixInActionNames = false).ConfigureApiBehaviorOptions(options =>
{
    options.SuppressModelStateInvalidFilter = true;

}).AddNewtonsoftJson(option =>
{
    option.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
    option.SerializerSettings.ContractResolver = new DefaultContractResolver();
    option.SerializerSettings.Converters.Add(new CustomNumbericDefaultValueConverter());
}).AddTextFormatters();
// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddServices(builder.Configuration);
var app = builder.Build();
RepositoryContainer.SetServiceProvider(app.Services);
app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true;
    options.EnableCors = true;
});

var envir = app.Environment.IsDevelopment();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllers();

app.MapControllerRoute(
    name: "DefaultApi",
    pattern: "{controller}/{action}/{id?}"
);
app.Run();
