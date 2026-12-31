using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mvc;
using Mc.Incentive.Task.Service;
using Mc.Incentive.Task.Service.HostWeb.Core;
using Mc.Incentive.Task.Service.mq;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MongoDB.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
// 启用猫酷基础依赖
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志

    // options.EnableThreadPoolInfoLog= true; // 启用线程日志（日志间隔时间为WriteThreadPoolInfoInMilliseconds）
    options.AllowSynchronousIO = true; // 兼容旧版组件中同步读取Request Body问题，不建议
    // options.EnableTracing= true; // 启用Tracing日志组件，默认启用
    // options.SectionNameForTracing = ""; // tracing配置名称，默认“Tracing”
    // options.EnableTracingFilter = true; // 启用全局 TracingFilter，默认启用
    // options.EnableCors = false; // 启用跨域配置，默认不启用（需要在UseMallcooMvcHandler中添加启用使用）
});
builder.Services.AddSystemWebAdapters();

// Add services to the container.

builder.Services.AddControllers()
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
        options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    })
    .AddTextFormatters();

builder.Services.AddCors(option => option.AddPolicy("Cors", policy => policy
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowAnyOrigin()));
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.TryAddSingleton<Incentive_Redis>();
builder.Services.AddRepositoryContainer();
//服务初始化
InitRegister.Init();

//消息队列初始化
RabbitMqClient.Init();

var app = builder.Build();
// 使用猫酷基础依赖
app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true; // 支持多次读取Request Body问题

});
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseHttpsRedirection();
}

app.UseRouting();
// 对 UseCors 的调用必须放在 UseRouting 之后，但在 UseAuthorization 之前。
// "Cors"为策略名称，与services.AddCors中的策略名称匹配
app.UseCors("Cors");
app.UseAuthorization();
app.UseSystemWebAdapters();

app.MapControllers();

app.Run();
