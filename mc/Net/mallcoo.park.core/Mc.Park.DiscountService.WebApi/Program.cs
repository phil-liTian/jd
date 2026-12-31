using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mobile.Api;
using Mallcoo.Liteapp.Intercept.Filter;
using Mc.Park.DiscountService.WebApi.Config;
using Mc.Park.DiscountService.WebApi.Extensions;
using Mc.Park.Entity;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true;
    options.InitMinThreads = Environment.ProcessorCount * 200;
    options.AllowSynchronousIO = true;
    options.EnableCors = true;
    options.EnableModelBindFromBodyOrForm = true;
});
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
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
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Mc Park Discount API", Version = "v1" });
    options.CustomSchemaIds(t => t.FullName);
});
builder.Services.AddControllers();
builder.Services.AddServices(builder.Configuration);
builder.Services.InitClient();

var app = builder.Build();
RepositoryContainer.SetServiceProvider(app.Services);
app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true;
    options.EnableCors = true;
});
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
    });
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllers();

app.MapControllerRoute(
    name: "DefaultApi",
    pattern: "{controller}/{action}/{id?}"
);
//风险接口拦截
InterceptManager.Init();
InterceptConstant.GroupName = "Park";

Mc.Park.Service.TDIdentifyUtil.AddHttpContextAccessor(builder.Services.BuildServiceProvider().GetService<IHttpContextAccessor>());

app.Run();
