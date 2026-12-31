using Newtonsoft.Json.Serialization;
using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Converters;
using Mc.Content.Entity;
using Mallcoo.AspNetCore.Mobile.Api;
using Mc.Content.ClientApp.WebApi;
using Mallcoo.Extensions.Configuration.K8S;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc.Formatters;
using System.Net.Mime;
using Microsoft.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);
builder.InitCustomConfiguration();
// 获取 XML 注释文件路径
var xmlFiles = Directory.GetFiles(AppContext.BaseDirectory, "*.xml");
builder.Services.AddSwaggerGen(options =>
{
    foreach (var xmlFile in xmlFiles)
    {
        options.IncludeXmlComments(xmlFile, true);
    }
});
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
    /*option.SerializerSettings.ContractResolver = new DefaultContractResolver();
    option.SerializerSettings.Converters.Add(new CustomNumbericDefaultValueConverter());*/
    option.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    option.SerializerSettings.ContractResolver = new DefaultContractResolver
    {
        NamingStrategy = new DefaultNamingStrategy()
    };
})
    .AddJsonOptions(config =>
    {
        config.JsonSerializerOptions.PropertyNamingPolicy = null;
    })
    .AddMvcOptions(options =>
    {
        foreach (var formatter in options.InputFormatters.OfType<NewtonsoftJsonInputFormatter>())
        {
            formatter.SupportedMediaTypes.Add(MediaTypeHeaderValue.Parse(MediaTypeNames.Text.Plain));
            formatter.SupportedMediaTypes.Add(MediaTypeHeaderValue.Parse(MediaTypeNames.Text.Html));
        }
    })
    .AddTextFormatters();
// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Mc content API", Version = "v1" });
    //不加这个，swagger显示页面可能会报错
    options.CustomSchemaIds(t => t.FullName);
});

builder.Services.AddServices(builder.Configuration);
var app = builder.Build();
app.UseHttpsRedirection();
RepositoryContainer.SetServiceProvider(app.Services);
app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true;
    options.EnableCors = true;
});

var envir = app.Environment.IsDevelopment();


app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);

});

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllers();

app.MapControllerRoute(
    name: "DefaultApi",
    pattern: "{controller}/{action}/{id?}"
);
app.Run();
