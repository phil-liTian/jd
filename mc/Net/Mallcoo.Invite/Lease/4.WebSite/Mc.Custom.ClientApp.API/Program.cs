using Mallcoo.AspNetCore.Tracing;
using Mallcoo.AspNetCore.Tracing.Filters;
using Mallcoo.Extensions.Hosting;
using Mc.ClientUser.Auth.CacheClient;
using Mc.Custom.ClientApp.API.Ext;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using Raven.CacheClient;
using Mc.Mobile.API.Util.Filters;
using MallCoo.Framework.MongoDB;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.Util;
using Mallcoo.AspNetCore.Formatter;
using Raven.Message.RabbitMQ;
using Mc.Custom.API.Service;
using Mallcoo.Extensions.Configuration.K8S;

var builder = WebApplication.CreateBuilder(args);
builder.InitCustomConfiguration();
builder.ConfigureMallcooHosting(options =>
{
    options.EnableConfigurationForServiceDescriptor = true;
    options.AllowSynchronousIO = true;
    options.EnableMinThreads = true;
    options.InitMinThreads = 500;
});

// Add services to the container.
builder.ConfigureMallcooTracing("Tracing");
builder.Services.Configure<ClientConfiguration>(builder.Configuration.GetSection("RedisSetting"));
#region 注册用户中心Cache
Mc.ClientUser.Cache.CacheExtensions.AddService(builder.Services);
UserAuthCacheExtensions.AddService(builder.Services);
#endregion

builder.Services.AddRepositorys(new MongoClientOptions {
    ConnString = builder.Configuration.GetConnectionString("MongoDB_Custom"),
    DbName = "SP_Custom",
    Sequence = new MongoSequence()
});

// 消息队列
builder.Services.AddRabbitMQHelper(builder.Configuration);
builder.Services.AddMallcooInnerService(builder.Configuration);

builder.Services.AddControllers(options =>
{
    options.ModelMetadataDetailsProviders.Clear();
    options.Filters.Add<GlobalConfigAttribute>();
    options.Filters.Add<TracingAttribute>();
    options.Filters.Add<ExceptionFilterAttribute>();
})
    .AddNewtonsoftJson(options =>
{
    options.SerializerSettings.Converters.Add(new IsoDateTimeConverter() { DateTimeFormat = "yyyy-MM-dd HH:mm:ss" });
    options.SerializerSettings.ContractResolver = new DefaultContractResolver();
}).AddTextFormatters();

ServiceContainer.RootServiceProvider = builder.Services.BuildServiceProvider();
builder.Services.AddHostedService<RabbitMQListenerService>();


var app = builder.Build();
app.UseMallcooHandler(options =>
{
    options.EnableBuffering = true;
    options.CustomExceptionOptions = CustomExceptionOptions.Of<object>(ex => new
    {
        m = -1,
        e = "未知的异常"
    });
});


app.UseRouting();
app.MapControllers();
app.Run();

