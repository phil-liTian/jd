using Mallcoo.AspNetCore.Converters;
using Mallcoo.AspNetCore.Mvc;
using Mallcoo.Extensions.Configuration.K8S;
using Mallcoo.Extensions.Hosting;
using Mallcoo.Extensions.Hosting.Enums;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using ShoppingMall.Repository;
using ShoppingMall.Service.Core;
using ShoppingMall.Service.HostCore;
using ShoppingMall.Service.HostCore.Common;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);
builder.InitCustomConfiguration(); // 必须放在CreateBuilder后的首行

//如果不设置，则拼接字符串时使用DateTime.Now在本地和k8s中的格式会不一样，导致mysql数据异常
var customCulture = new CultureInfo("zh-CN");
// 设置自定义的日期时间格式
customCulture.DateTimeFormat.ShortDatePattern = "yyyy/M/d";
customCulture.DateTimeFormat.LongTimePattern = "HH:mm:ss";
CultureInfo.DefaultThreadCurrentCulture = customCulture;
CultureInfo.DefaultThreadCurrentUICulture = customCulture;

// 【必须】启用猫酷基础依赖
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    options.AllowSynchronousIO = true; // 兼容旧版组件中同步读取Request Body问题
    options.InitMinThreads = 200 * Environment.ProcessorCount;
});

IConfiguration configuration = builder.Configuration;


builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // 【可选】WARNING!!! 兼容旧版（不使用Model参数校验）（如：请求参数中枚举值不存在，则会返回400错误）
        options.SuppressModelStateInvalidFilter = true;
    })
    .AddNewtonsoftJson(options =>
    {
        // 启用null值和空字符串转换为值类型报错问题的Converter
        options.SerializerSettings.Converters.Add(new CustomNumbericDefaultValueConverter());
        // 修改时间的序列化方式
        options.SerializerSettings.Converters.Add(new MyCustomDateTimeConverter() { DateTimeFormat = "yyyy/MM/dd HH:mm:ss" });
        options.SerializerSettings.ContractResolver = new DefaultContractResolver();
        options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Mallcoo Shopping MpApi", Version = "v1" });

    //不加这个，swagger显示页面可能会报错，主要是旧版的路由重复问题
    c.CustomSchemaIds(t => t.FullName);
}).AddSwaggerGenNewtonsoftSupport();

builder.Services.AddRepositoryContainer("ShoppingMall.Open.Repository");
builder.Services.AddRepositoryContainer("ShoppingMall.Service.Repository");
builder.Services.AddRepositoryContainer("ShoppingMall.General");
builder.Services.AddRepositoryContainer("ShoppingMall.ThirdParty.Service");
builder.Services.InitGlobalService();

var app = builder.Build();
// 【必须】使用猫酷基础依赖
app.UseMallcooHandler(options =>
{
    options.EnableBuffering = true; // 支持多次读取Request Body问题
    options.EnableDoubleSlashHandler = DoubleSlashHandlerType.ALL;
});
app.UseRouting();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Configuration["Tracing:Environment"] == "0")
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();

