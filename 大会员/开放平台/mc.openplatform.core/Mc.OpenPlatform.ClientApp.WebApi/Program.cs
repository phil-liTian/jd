using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;
using Mallcoo.AspNetCore.Formatter;
using Microsoft.AspNetCore.Builder;
using Mallcoo.AspNetCore.Mvc;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.ClientApp.WebApi;
using Mc.OpenPlatform.Client.Auth.Filters;
using Mc.OpenPlatform.ClientApp.WebApi.Filters;
using Microsoft.OpenApi.Models;
using Mallcoo.AspNetCore.Tracing.Filters;
using Mallcoo.AspNetCore.Converters;
using Mc.OpenPlatform.ClientApp.WebApi.Util;

var builder = WebApplication.CreateBuilder(args);
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true;
    options.AllowSynchronousIO = true;
    options.EnableCors = true;
    options.EnableModelBindFromBodyOrForm = true;

});
builder.Services.AddControllers(option => {
    option.Filters.Add<ApiLogAttribute>();
    option.Filters.Add(new OpenAuthCheck("OpenApi"));
    option.Filters.Add<ExceptionAttribute>();

}).ConfigureApiBehaviorOptions(options =>
{
    options.SuppressModelStateInvalidFilter = true;

}).AddNewtonsoftJson(option =>
{
    option.SerializerSettings.DateFormatString = "yyyy/MM/dd HH:mm:ss";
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
