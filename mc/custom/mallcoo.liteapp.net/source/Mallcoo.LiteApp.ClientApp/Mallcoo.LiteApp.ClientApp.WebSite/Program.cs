using Com.Ctrip.Framework.Apollo;
using Mallcoo.AspNetCore.Mobile.Hybrid;
using Mallcoo.Extensions.Configuration.K8S;
using Mallcoo.Extensions.Hosting.Enums;
using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.UserRiskControlClient;
using Mallcoo.LiteApp.ClientApp.WebSite.Filters;
using Mallcoo.LiteApp.ClientApp.WebSite.Util;
using Raven.Rpc.HttpProtocol.Tracing;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);
builder.InitCustomConfiguration(); // 必须放在CreateBuilder后的首行
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true;
    options.AllowSynchronousIO = true;
    options.EnableExceptionFilter = true;
    options.NewtonsoftJsonDateTimeFormat = "yyyy-MM-dd HH:mm:ss";
});
// Apollo config start
builder.Configuration.AddApollo(builder.Configuration.GetSection("apollo")).AddDefault();
builder.Services.Configure<ApolloConfigForPassportVM>(builder.Configuration);
builder.Services.AddSingleton<ApolloConfigForPassportService>();
// Apollo config end


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "小程序基座",
        Version = "v1",
        Description = "小程序基座相关接口"
    });
    // 用全限定名当 schemaId，永不再冲突
    c.CustomSchemaIds(type => type.FullName);
    // 如果项目生成 XML 注释，就加下面两行
    var xml = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xml);
    if (File.Exists(xmlPath)) c.IncludeXmlComments(xmlPath);
});
var services = builder.Services;
services.AddSingleton(services);
var configuration = builder.Configuration;
var configContainer = configuration.Get<GlobalConfigContainer>();
//初始化配置
GlobalConfigContainerUtil.Init(configContainer);


GlobalAppContext.ServiceProvider = services.BuildServiceProvider();


//初始化
var mallClinet = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Server_MallClient, timeout: 5000);
mallClinet.RegistTracing(WebConfig.SystemId, WebConfig.SystemName, WebConfig.EnvironmentType);
Mc.Mall.Client.APIClient.Init(mallClinet);

var userClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Server_UserClient);
userClient.RegistTracing(WebConfig.SystemId, WebConfig.SystemName, WebConfig.EnvironmentType);
Mc.ClientUser.Service.Client.APIClient.Init(userClient);

var liteAppClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Server_LiteAppClient);
liteAppClient.RegistTracing(WebConfig.SystemId, WebConfig.SystemName, WebConfig.EnvironmentType);
Mallcoo.LiteApp.API.Client.LiteAppServiceClient.Init(liteAppClient);

var opClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Server_OPClient);
opClient.RegistTracing(WebConfig.SystemId, WebConfig.SystemName, WebConfig.EnvironmentType);
Mc.OPService.Client.APIClient.Init(opClient);

var commonClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Server_CommonClient);
commonClient.RegistTracing(WebConfig.SystemId, WebConfig.SystemName, WebConfig.EnvironmentType);
Mc.Common.Service.Client.CommonServiceClient.Init(commonClient);

var memberRpc = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_Member);
memberRpc.RegistTracing(WebConfig.SystemId, WebConfig.SystemName, WebConfig.EnvironmentType);
Mc.MemberPro.Service.Client.APIClient.Init(memberRpc);

var openPlatformRpc = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Server_OpenPlatform);
openPlatformRpc.RegistTracing(WebConfig.SystemId, WebConfig.SystemName, WebConfig.EnvironmentType);
Mc.OpenPlatform.Service.Client.APIClient.Init(openPlatformRpc);

//初始化
var userRiskControlClinet = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Server_UserRiskControl, timeout: 1000);
userRiskControlClinet.RegistTracing(WebConfig.SystemId, WebConfig.SystemName, WebConfig.EnvironmentType);
UserRiskControlClient.Init(userRiskControlClinet);


var app = builder.Build();

app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true;
    options.EnableDoubleSlashHandler = DoubleSlashHandlerType.ALL; // 启用URL中多斜杠问题兼容，默认不启用
    options.EnableFileAuthRedirect = true;
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();
// 2. 启用中间件
app.UseSwagger();           // 生成 JSON
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/a/liteapp/swagger/v1/swagger.json", "My API V1");
    c.RoutePrefix = "swagger";   // 此时地址是 /swagger/index.html
});

//跳转小程序
app.MapControllerRoute(
  name: "navigateToMiniProgram",
  pattern: "{mid}/navigateToMiniProgram",
  defaults: new { controller = "Redirect", action = "NavigateToMiniProgram" }
);


app.MapControllerRoute(
  name: "NotThisEnv",
  pattern: "{mid}/NotThisEnv",
  defaults: new { controller = "Redirect", action = "NotThisEnv" }
);


app.MapControllerRoute(
    name: "Test",
    pattern: "Test/{action}",
    defaults: new { controller = "Test", action = "Invoke" }
);

app.MapControllerRoute(
     name: "CoderPark",
     pattern: "{miniId}/park/index/index/{mid?}",
     defaults: new { controller = "Home", action = "CoderPark" },
     constraints: new { miniId = @"\d{1,4}" }
);

app.MapControllerRoute(
     name: "CoderV2RouteWx",
     pattern: "v2/{miniId}/{auth}.txt",
     defaults: new { controller = "Home", action = "CodeV2Identity" },
      constraints: new {miniId = @"\d{1,4}" }
);

app.MapControllerRoute(
     name: "CoderV2RouteAli",
     pattern: "v2/{miniId}/{auth}.html",
     defaults: new { controller = "Home", action = "CodeV2Identity" },
      constraints: new { miniId = @"\d{1,4}" }
);

app.MapControllerRoute(
     name: "Coder2RouteWx",
     pattern: "{env}/{miniId}/{auth}.txt",
     defaults: new { controller = "Home", action = "Code2Identity" },
      constraints: new { env = @"\d*", miniId = @"\d{1,4}" }
);

app.MapControllerRoute(
   name: "NavigateToSourceSite",
   pattern: "{miniappId}/{business}/{mid}/{bcontroller?}/{baction?}/{id?}",
   defaults: new { controller = "Redirect", action = "NavigateToSourceSite" },
    constraints: new { miniappId = @"\d{1,4}", business = @"[a-zA-Z]*" }
);


app.MapControllerRoute(
  name: "NavigateToSourceSite2",
  pattern: "{env}/{miniId}/{mid}/{other}/{type}/{business}/{bcontroller?}/{baction?}/{id?}",
  defaults: new { controller = "Home", action = "NavigateToSourceSite2"},
   constraints: new { miniId = @"\d{1,4}", env = @"\d*" }
);

app.MapControllerRoute(
    name: "OldVersionPage",
    pattern: "{mid}/short/{id?}",
    defaults: new { controller = "OldVersion", action = "Index" }
    );
app.MapControllerRoute(
    name: "apple-app-site-association",
    pattern: "{mid}/apple-app-site-association",
    defaults: new { controller = "Home", action = "UniversalLink" }
    );
app.MapControllerRoute(
    name: "ShortDefault",
    pattern: "{ShortKey}",
    defaults: new { controller = "Short", action = "Index" },
    constraints: new { ShortKey = @"^[^\/]*" }
     );
app.MapControllerRoute(
    name: "RedirectDefault",
    pattern: "{mid}/Redirect/{shortKey}",
    defaults: new { controller = "Redirect", action = "Index" },
    constraints: new { ShortKey = @"^[^\/]*" }
     );
app.MapControllerRoute(
    name: "Default",
    pattern: "{mid}/{controller}/{action}/{id?}",
    defaults: new { controller = "Home", action = "Index" }
     );
app.Run();



