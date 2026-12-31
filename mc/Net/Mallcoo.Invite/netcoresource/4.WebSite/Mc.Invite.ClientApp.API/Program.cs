using Mallcoo.AspNetCore.Tracing;
using Mallcoo.AspNetCore.Tracing.Filters;
using Mallcoo.Extensions.Hosting;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Auth.CacheClient;
using Mc.Invite.ClientApp.API.Ext;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using Mc.Invite.ClientApp.Repository;
using Raven.CacheClient;
using Mc.Invite.Util;
using Mc.Mobile.API.Util.Filters;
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
var cnf = builder.Configuration.GetSection("RedisSetting");
builder.Services.Configure<ClientConfiguration>(builder.Configuration.GetSection("RedisSetting"));
#region 注册用户中心Cache
Mc.ClientUser.Cache.CacheExtensions.AddService(builder.Services);
UserAuthCacheExtensions.AddService(builder.Services);
#endregion

builder.Services.AddRepositorys(new MongoClientOptions {
    ConnString = builder.Configuration.GetConnectionString("MongoDB_Invit"),
    DbName = "SP_Custom",
    Sequence = new MongoSequence()
});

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
});


ServiceContainer.RootServiceProvider = builder.Services.BuildServiceProvider();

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

