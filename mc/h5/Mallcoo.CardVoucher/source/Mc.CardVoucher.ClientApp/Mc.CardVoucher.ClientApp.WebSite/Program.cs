using Mallcoo.AspNetCore.Mobile.Hybrid;
using Mc.CardVoucher.ClientApp.WebSite;
using MongoDB.Repository;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;
using Mallcoo.AspNetCore.Formatter;
using Microsoft.OpenApi.Models;
using Mallcoo.Extensions.Configuration.K8S;

var builder = WebApplication.CreateBuilder(args);
builder.InitCustomConfiguration(); // 必须放在CreateBuilder后的首行
// 【必须】启用猫酷基础依赖
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    options.AllowSynchronousIO = true; // 兼容旧版组件中同步读取Request Body问题
    // options.EnableThreadPoolInfoLog = true; // 启用线程日志（日志间隔时间为WriteThreadPoolInfoInMilliseconds）
    options.EnableCors = true;
    options.EnableModelBindFromBodyOrForm = true;
    options.InitMinThreads = 200 * Environment.ProcessorCount;
});

// Add services to the container.
builder.Services.AddControllersWithViews()
    .ConfigureApiBehaviorOptions(options =>
    {
        // WARNING!!! 兼容旧版（不使用Model参数校验）（如：请求参数中枚举值不存在，则会返回400错误）
        options.SuppressModelStateInvalidFilter = true;
    })
    .AddNewtonsoftJson(options =>
    {
        // 修改时间的序列化方式
        options.SerializerSettings.Converters.Add(new IsoDateTimeConverter() { DateTimeFormat = "yyyy/MM/dd HH:mm:ss" });
        options.SerializerSettings.ContractResolver = new DefaultContractResolver();
        options.SerializerSettings.NullValueHandling = NullValueHandling.Include; // 影响前端展示
    })
    .AddTextFormatters();
// GlobalConfiguration.Configuration.Formatters.JsonFormatter.SerializerSettings.Converters.Add(new IsoDateTimeConverter { DateTimeFormat = "yyyy'/'MM'/'dd' 'HH':'mm':'ss" });

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Mallcoo Coupon Web Api", Version = "v1" });
    // 遍历输出目录下所有xml文件
    var xmlFiles = Directory.GetFiles(AppContext.BaseDirectory, "*.xml", SearchOption.TopDirectoryOnly);
    foreach (var xmlFile in xmlFiles)
    {
        c.IncludeXmlComments(xmlFile, includeControllerXmlComments: true);
    }

    //不加这个，swagger显示页面可能会报错，主要是旧版的路由重复问题
    c.CustomSchemaIds(t => t.FullName);
});

builder.Services.AddRepositoryContainer();
GlobalService.Init();

var app = builder.Build();
// 【必须】使用猫酷基础依赖
app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true; // 支持多次读取Request Body问题

});

bool swaggerEnabled = builder.Configuration.GetValue<bool>("Swagger:Enabled");
if (swaggerEnabled)
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


if (app.Environment.IsDevelopment())
{
    //app.UseSwagger();
    //app.UseSwaggerUI();
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStaticFiles();

app.UseRouting();
app.UseCors("Cors");
app.UseAuthorization();


app.MapControllerRoute(name: "TestApi", pattern: "Test/{action}");

app.MapControllerRoute(name: "DefaultApi", pattern: "api/{controller}/{action}");

app.MapControllerRoute(
    name: "Default",
    pattern: "{mid}/{controller}/{action}",
    defaults: new { controller = "MyCoupon", action = "Index" },
    constraints: new { mid = @"[\d]*" }
);

app.MapDefaultControllerRoute();

app.Run();
