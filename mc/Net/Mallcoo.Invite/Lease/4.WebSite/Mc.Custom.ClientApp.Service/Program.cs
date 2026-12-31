using Mallcoo.AspNetCore.Tracing;
using Mallcoo.AspNetCore.Tracing.Filters;
using Mallcoo.Extensions.Configuration.K8S;
using Mallcoo.Extensions.Hosting;
using MallCoo.Framework.MongoDB;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.Ext;
using Mc.Custom.Util;
using Mc.Mobile.API.Util.Filters;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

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

builder.Services.AddRepositorys(new MongoClientOptions {
    ConnString = builder.Configuration.GetConnectionString("MongoDB_Custom"),
    DbName = "SP_Custom",
    Sequence = new MongoSequence()
});

builder.Services.AddHttpClient();

builder.Services.AddMallcooInnerService(builder.Configuration);
builder.Services.AddSingleton<LeaseOAService>();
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
        e = "Î´ÖªµÄÒì³£"
    });
});


app.UseRouting();
app.MapControllers();
app.Run();

