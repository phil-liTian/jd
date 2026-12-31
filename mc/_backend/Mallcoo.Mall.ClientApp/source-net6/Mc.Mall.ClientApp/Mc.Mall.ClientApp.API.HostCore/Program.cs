using Mallcoo.AspNetCore.Mobile.Api;
using Mc.Mall.ClientApp.API.HostCore.Config;
using Mc.Mall.ClientApp.Service.Extensions;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json.Serialization;
using Mallcoo.AspNetCore.Formatter;
using Newtonsoft.Json;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true;
    options.AllowSynchronousIO= true;
    options.EnableCors = true;
    options.EnableModelBindFromBodyOrForm = true;
});

// Add services to the container.
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // WARNING!!! 兼容旧版（不使用Model参数校验）（如：请求参数中枚举值不存在，则会返回400错误）
        options.SuppressModelStateInvalidFilter = true;
    })
    .AddNewtonsoftJson(option =>
    {
        option.SerializerSettings.DateFormatString = "yyyy/MM/dd HH:mm:ss";
        option.SerializerSettings.ContractResolver = new DefaultContractResolver();
        option.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    })
    .AddTextFormatters();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Mc Home API", Version = "v1" });
    options.CustomSchemaIds(t => t.FullName);
});

builder.Services.AddServices(builder.Configuration);
builder.Services.InitClient();

var app = builder.Build();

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

app.Run();
