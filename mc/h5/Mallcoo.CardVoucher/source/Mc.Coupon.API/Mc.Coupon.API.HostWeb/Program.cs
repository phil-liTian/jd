using Mallcoo.AspNetCore.Converters;
using Mallcoo.AspNetCore.Mvc;
using Mallcoo.Extensions.Configuration.K8S;
using Mallcoo.Framework.Apollo;
using Mc.Coupon.API.HostCore.Core;
using Mc.Coupon.API.Service.Core;
using Mc.HF.Staging.Client.Extensions;
using MongoDB.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.InitCustomConfiguration(); // 必须放在CreateBuilder后的首行
// 【必须】启用猫酷基础依赖
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    options.AllowSynchronousIO = true; // 兼容旧版组件中同步读取Request Body问题
    options.InitMinThreads = 200 * Environment.ProcessorCount;
});
builder.Services.AddSystemWebAdapters();

// Add services to the container.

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
builder.Services.AddSwaggerGen().AddSwaggerGenNewtonsoftSupport();


builder.Services.AddStagingService(builder.Configuration);
builder.Services.AddRepositoryContainer();
ServiceCoreConfig.InitShardServiceClient();

//apollo初始化
ApolloOptionsManager.AddApollo().AddDefault();
ApolloConfigurationManager.Add<ApolloApplicationConfig>().Wait();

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
    app.UseSwaggerUI();
    //app.UseHttpsRedirection();

}

app.UseRouting();

app.UseAuthorization();
app.UseSystemWebAdapters();

app.MapControllers();

app.Run();
