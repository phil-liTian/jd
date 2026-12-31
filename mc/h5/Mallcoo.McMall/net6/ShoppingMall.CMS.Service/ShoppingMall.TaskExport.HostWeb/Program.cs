using Mallcoo.AspNetCore.Converters;
using Mallcoo.AspNetCore.Mvc;
using Mallcoo.Extensions.Configuration.K8S;
using Mc.HF.Staging.Client.Extensions;
using Mc.MPUserIdentity.AuthService.Client;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using ShoppingMall.Repository;
using ShoppingMall.TaskExport.HostWeb;

var builder = WebApplication.CreateBuilder(args);
builder.InitCustomConfiguration(); // 必须放在CreateBuilder后的首行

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
        options.SerializerSettings.ContractResolver = new DefaultContractResolver();
        options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    });
//builder.Services.AddHttpContextAccessor();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddStagingService(configuration);
builder.Services.AddRepositoryContainer("ShoppingMall.Open.Repository");
builder.Services.AddRepositoryContainer("ShoppingMall.CMS.Repository");
builder.Services.AddRepositoryContainer("ShoppingMall.General");
builder.Services.InitGlobalService();

var app = builder.Build();

// 【必须】使用猫酷基础依赖
app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true; // 支持多次读取Request Body问题
});

// Configure the HTTP request pipeline.
app.UseStaticHttpContext();

app.UseRouting();

app.UseAuthorization();

app.MapControllers();

app.Run();
