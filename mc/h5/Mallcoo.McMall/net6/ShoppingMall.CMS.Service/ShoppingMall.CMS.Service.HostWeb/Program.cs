using Mallcoo.AspNetCore.Converters;
using Mc.HF.Staging.Client.Extensions;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;
using ShoppingMall.CMS.Service.HostWeb;
using ShoppingMall.Repository;
using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.MP;
using System.Globalization;
using ShoppingMall.CMS.Service.HostWeb.Core;
using ShoppingMall.Web.Util;
using Microsoft.AspNetCore.Http.Features;
using Mallcoo.Extensions.Configuration.K8S;

var builder = WebApplication.CreateBuilder(args);
builder.InitCustomConfiguration(); // 必须放在CreateBuilder后的首行

// 配置表单选项
builder.Services.Configure<FormOptions>(options =>
{
    options.ValueCountLimit = 3072; // 将表单字段数量限制增加到2048
});


builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    // WARNING!!! 兼容旧版（不使用Model参数校验）（如：请求参数中枚举值不存在，则会返回400错误）
    options.SuppressModelStateInvalidFilter = true;
}).AddNewtonsoftJson(options =>
{
    options.SerializerSettings.Converters.Add(new CustomNumbericDefaultValueConverterSpec());
    // 修改时间的序列化方式
    options.SerializerSettings.Converters.Add(new CustomDateTimeConverter("yyyy/MM/dd HH:mm:ss", "yyyy-MM-dd HH:mm:ss", "yyyy-MM-ddTHH:mm:ss"));
    options.SerializerSettings.ContractResolver = new DefaultContractResolver();
    options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
})
    .AddTextFormatters();
//如果不设置，则拼接字符串时使用DateTime.Now在本地和k8s中的格式会不一样，导致mysql数据异常
var customCulture = new CultureInfo("zh-CN");
// 设置自定义的日期时间格式
customCulture.DateTimeFormat.ShortDatePattern = "yyyy/M/d";
customCulture.DateTimeFormat.LongTimePattern = "HH:mm:ss";
CultureInfo.DefaultThreadCurrentCulture = customCulture;
CultureInfo.DefaultThreadCurrentUICulture = customCulture;
builder.Services.AddControllers(options =>
{
    options.ModelBinderProviders.Insert(0, new RouteAndQueryModelBinderProvider());
});

builder.ConfigureMallcooMPHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    options.AllowSynchronousIO = true; // 兼容旧版组件中同步读取Request Body问题
    options.MPAuthServiceClientUri = builder.Configuration.GetSection("SiteDomain_CMSAuthService").Get<string>(); // MP后台用户授权地址
    options.EnableModelBindFromBodyOrForm = true;
});

IConfiguration configuration = builder.Configuration;

// Add services to the container.
builder.Services.AddStagingService(configuration);
builder.Services.InitGlobalService();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Cors",
        builder => builder
        .AllowAnyHeader()
        .AllowAnyMethod()
        .SetIsOriginAllowed(origin => true)
        .AllowCredentials());
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Mallcoo Shopping MpApi", Version = "v1" });

    //不加这个，swagger显示页面可能会报错，主要是旧版的路由重复问题
    c.CustomSchemaIds(t => t.FullName);
});

builder.Services.AddRepositoryContainer("ShoppingMall.Open.Repository");
builder.Services.AddRepositoryContainer("ShoppingMall.CMS.Repository");
builder.Services.AddRepositoryContainer("ShoppingMall.General");
builder.Services.AddRepositoryContainer("ShoppingMall.ThirdParty.Service");

var app = builder.Build();
// 使用猫酷基础依赖
app.UseMallcooMPHandler(options =>
{
    options.EnableBuffering = true; // 支持多次读取Request Body问题

});


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseRouting();

app.UseCors("Cors");


app.UseAuthorization();

app.MapDefaultControllerRoute();

app.Run();
