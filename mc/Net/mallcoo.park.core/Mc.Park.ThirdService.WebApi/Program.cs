using Mallcoo.AspNetCore.Mobile.Api;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;
using Mallcoo.AspNetCore.Formatter;
using Mc.Park.ThirdService.WebApi.Util;
using Mc.Park.ThirdService.WebApi.Extensions;
using Mc.Park.Entity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true;
    options.InitMinThreads = Environment.ProcessorCount * 200;
    options.AllowSynchronousIO = true;
    options.EnableCors = true;
    options.EnableModelBindFromBodyOrForm = true;
    options.EnableExceptionFilter = true;
});

builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    // WARNING!!! 兼容旧版（不使用Model参数校验）（如：请求参数中枚举值不存在，则会返回400错误）
    options.SuppressModelStateInvalidFilter = true;
})
    .AddNewtonsoftJson(option =>
    {
        option.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
        option.SerializerSettings.ContractResolver = new DefaultContractResolver();
        option.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    })
    .AddTextFormatters();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddServices(builder.Configuration);
builder.Services.Init();

var app = builder.Build();
RepositoryContainer.SetServiceProvider(app.Services);
app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true;
    options.EnableCors = true;
});
// Configure the HTTP request pipeline.
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllers();

app.MapControllerRoute(
    name: "DefaultApi",
    pattern: "{controller}/{action}/{id?}"
);
app.Run();
