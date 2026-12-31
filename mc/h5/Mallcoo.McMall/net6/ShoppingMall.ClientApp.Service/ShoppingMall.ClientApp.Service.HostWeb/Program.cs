using Mallcoo.AspNetCore.Mobile.Api;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using ShoppingMall.ClientApp.Service.HostWeb;
using ShoppingMall.Repository;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using Mallcoo.AspNetCore.Converters;
using Mallcoo.AspNetCore.Formatter;
using ShoppingMall.ClientApp.Service.HostWeb.Core;
using Mallcoo.Extensions.Hosting;
using Mallcoo.Extensions.Hosting.Enums;
using Google.Protobuf.WellKnownTypes;
using System.Globalization;
using Mallcoo.Extensions.Configuration.K8S;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);
builder.InitCustomConfiguration(); // 必须放在CreateBuilder后的首行

//如果不设置，则拼接字符串时使用DateTime.Now在本地和k8s中的格式会不一样，导致mysql数据异常
var customCulture = new CultureInfo("zh-CN");
// 设置自定义的日期时间格式
customCulture.DateTimeFormat.ShortDatePattern = "yyyy/M/d";
customCulture.DateTimeFormat.LongTimePattern = "HH:mm:ss";
CultureInfo.DefaultThreadCurrentCulture = customCulture;
CultureInfo.DefaultThreadCurrentUICulture = customCulture;


// 启用猫酷基础依赖
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    options.InitMinThreads = Math.Max(Environment.ProcessorCount * 16, 64);
    options.EnableModelBindFromBodyOrForm = true;
    options.AllowSynchronousIO = true; // 兼容旧版组件中同步读取Request Body问题，不建议
    options.EnableCors = false; // 启用跨域配置，默认不启用（需要在UseMallcooMvcHandler中添加启用使用）

    options.EnableGlobalFilter = false;
});
builder.Services.AddSystemWebAdapters();
// Add services to the container.

builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    // WARNING!!! 兼容旧版（不使用Model参数校验）（如：请求参数中枚举值不存在，则会返回400错误）
    options.SuppressModelStateInvalidFilter = true;
}).AddNewtonsoftJson(options =>
{
    options.SerializerSettings.Converters.Add(new CustomNumbericDefaultValueConverterSpec());
    // 修改时间的序列化方式
    options.SerializerSettings.Converters.Add(new IsoDateTimeConverter() { DateTimeFormat = "yyyy-MM-dd HH:mm:ss" });
    options.SerializerSettings.ContractResolver = new DefaultContractResolver();
    options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    //options.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
})
    .AddTextFormatters();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Mallcoo Shopping Api", Version = "v1" });

    c.IncludeXmlComments(GetPath("ShoppingMall.ClientApp.BusinessModel"));
    c.IncludeXmlComments(GetPath("ShoppingMall.ClientApp.Code"));
    c.IncludeXmlComments(GetPath("ShoppingMall.ClientApp.Service.HostWeb"));
    c.IncludeXmlComments(GetPath("ShoppingMall.ClientApp.ServiceModel"));
    c.IncludeXmlComments(GetPath("ShoppingMall.ContractModel"));
    c.IncludeXmlComments(GetPath("ShoppingMall.Entity"));
    c.IncludeXmlComments(GetPath("ShoppingMall.Enum"));

    // 可选：启用枚举值的说明（如果使用枚举）
    c.UseInlineDefinitionsForEnums();

    //不加这个，swagger显示页面可能会报错，主要是旧版的路由重复问题
    c.CustomSchemaIds(t => t.FullName);

    static string GetPath(string name)
    {
        // 加载项目的 XML 文档文件
        var xmlFile = $"{name}.xml";
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        return xmlPath;
    }
});
builder.Services.AddRepositoryContainer("ShoppingMall.Open.Repository");
builder.Services.AddRepositoryContainer("ShoppingMall.ClientApp.Repository");
builder.Services.AddRepositoryContainer("ShoppingMall.General");
builder.Services.AddRepositoryContainer("ShoppingMall.ThirdParty.Service");
builder.Services.InitGlobalService();

//部分接口支持mp后台调用
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowMpOrigin", policy =>
    {
        policy.WithOrigins("https://mem-m.shenyekeji.com", "https://mem-m-t.shenyekeji.com")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});


var app = builder.Build();
// 使用猫酷基础依赖
app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true; // 支持多次读取Request Body问题
    options.EnableDoubleSlashHandler = DoubleSlashHandlerType.ALL;

});
//app.UseShoppingHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || (WebConfig.CompletePay_Url?.Contains("mem-m-t.shenyekeji.com") ?? false))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseRouting();

app.UseCors();

app.UseSystemWebAdapters();
app.UseAuthorization();

app.MapDefaultControllerRoute();

app.Run();
