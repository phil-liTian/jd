using Mallcoo.AspNetCore.Converters;
using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mvc;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using System;
using Mc.Settlement.Service.HostWeb;
using System.IO;
using Microsoft.Extensions.Configuration;
using Com.Ctrip.Framework.Apollo;
using Mc.Settlement.Service.HostWeb.Filters;


var builder = WebApplication.CreateBuilder(args);
// 【必须】启用猫酷基础依赖
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    options.InitMinThreads = 200 * Environment.ProcessorCount;
    options.AllowSynchronousIO = true; // 兼容旧版组件中同步读取Request Body问题
});
builder.Services.AddSystemWebAdapters();

// Add services to the container.

// TODO: 注意Filter顺序测试
builder.Services.AddControllers(options =>
{
    //options.Filters.Add<GlobalConfigAttribute>();
    options.Filters.Add<SettlementExceptionFilterAttribute>();
})
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Clear();
    })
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
        options.SerializerSettings.Converters.Add(new IsoDateTimeConverter() { DateTimeFormat = "yyyy-MM-dd HH:mm:ss" });
        options.SerializerSettings.ContractResolver = new DefaultContractResolver();
        options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    })
    .AddMsgPackSerializerFormatters()
    .AddTextFormatters();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    //不加这个，swagger显示页面可能会报错，主要是旧版的路由重复问题
    c.CustomSchemaIds(t => t.FullName);
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "HostWeb", Version = "v1" });
    var file = Path.Combine(AppContext.BaseDirectory, "Mc.Settlement.Service.HostWeb.xml");
    var path = Path.Combine(AppContext.BaseDirectory, file);

    var file1 = Path.Combine(AppContext.BaseDirectory, "Mc.Settlement.Service.ContractModel.xml");
    var path1 = Path.Combine(AppContext.BaseDirectory, file1);
    c.IncludeXmlComments(path);
    c.IncludeXmlComments(path1);
    c.OrderActionsBy(o => o.RelativePath);
});

//builder.Services.AddBuisinessAndRepositoryContainer();
//ServiceConfig.Init();
builder.Services.ConfigureServices(builder.Configuration);

//添加Apollo配置
//builder.Host.ConfigureAppConfiguration((hostingContext, config) =>
//{
//    var env = hostingContext.HostingEnvironment;

//    // 添加 Apollo 配置源
//    config.AddApollo(config.Build().GetSection("Apollo"))
//          .AddDefault();
//});

builder.Configuration.AddApollo(builder.Configuration.GetSection("Apollo")).AddDefault();

var app = builder.Build();

// 【必须】使用猫酷基础依赖
app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true; // 支持多次读取Request Body问题

});
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "HostWeb v1"));


}

app.UseRouting();
app.UseAuthorization();
app.UseSystemWebAdapters();

// WARNING: 未使用Area访问
//app.MapAreaControllerRoute( areaName: "Spend", name: "SpendAPI", pattern: "Spend/{controller}/{action}/{id?}", defaults: new { });
//app.MapAreaControllerRoute( areaName: "Auth", name: "AuthApi", pattern: "Auth/{controller}/{action}/{id?}", defaults: new { });
//app.MapAreaControllerRoute( areaName: "Alipay", name: "AlipayApi", pattern: "Alipay/{controller}/{action}/{id?}", defaults: new { });

app.MapControllerRoute(name: "DefaultApi", pattern: "{controller}/{action}/{id?}", defaults: new { });
app.MapControllers();

app.Run();
