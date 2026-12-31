using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mvc;
using Mc.MemberPro.Service;
using Mc.MemberPro.Service.HostCore.Core;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Net.Http.Headers;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json.Serialization;
using Raven.Rpc.Tracing.WebHost;
using System.Net.Mime;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

// 启用猫酷基础依赖
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true;
    options.AllowSynchronousIO = true;
    options.EnableCors = true;
});

// Add services to the container.

builder.Services.AddControllers()
.AddNewtonsoftJson(option =>
{
    option.SerializerSettings.DateFormatString = "yyyy/MM/dd HH:mm:ss";
    option.SerializerSettings.ContractResolver = new DefaultContractResolver();
})
.AddTextFormatters()
 .ConfigureApiBehaviorOptions(options =>
 {
     // WARNING!!! 兼容旧版（不使用Model参数校验）（如：请求参数中枚举值不存在，则会返回400错误）
     options.SuppressModelStateInvalidFilter = true;
 });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Mc VIP Service", Version = "v1" });
    //不加这个，swagger显示页面可能会报错
    options.CustomSchemaIds(t => t.FullName);
});

builder.Services.ShardServiceClientInit();

//注入Repository 和 service
builder.Services.AddBasicService();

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
    app.UseSwaggerUI();
}

app.UseRouting();

app.UseStaticFiles();

app.UseAuthorization();

app.MapControllerRoute(
    name: "DefaultApi",
    pattern: "{controller}/{action}/{id?}"
);

app.Run();
