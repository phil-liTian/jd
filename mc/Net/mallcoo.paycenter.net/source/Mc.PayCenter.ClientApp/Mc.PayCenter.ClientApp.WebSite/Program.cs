using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mobile.Web;
using Mc.PayCenter.Client;
using Mc.PayCenter.ClientApp.API;
using Mc.PayCenter.Util;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();


builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true;
    options.AllowSynchronousIO = true;
    options.EnableExceptionFilter = true;
});

builder.Services.AddControllersWithViews()
  .AddNewtonsoftJson(option =>
  {
      option.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
  })
  .AddTextFormatters();

builder.Services.AddEndpointsApiExplorer();

var services = builder.Services;
services.AddSingleton(services);
var configuration = builder.Configuration;
var configContainer = configuration.Get<GlobalConfigContainer>();
//初始化配置
GlobalConfigContainerUtil.Init(configContainer);


builder.Services.AddSingleton<IBusinessCircleServiceProxy, BusinessCircleServiceProxy>();
builder.Services.AddSingleton<IOfflineAccountServiceProxy, OfflineAccountServiceProxy>();
builder.Services.AddSingleton<IPayServiceProxy, PayServiceProxy>();
builder.Services.AddSingleton<IWithHoldingServiceProxy, WithHoldingServiceProxy>();
builder.Services.AddSingleton<PayApplication>();

#region 添加客户端
var payServer = new RpcHttpClient(configuration.GetValue<string>("PayCenterServer"));
payServer.RegistTracing(configuration.GetValue<string>("Tracing:SystemID"), configuration.GetValue<string>("Tracing:SystemName"), configuration.GetValue<string>("Tracing:Environment"));
PayService.Init(payServer);
var opServiceRpc = new RpcHttpClient(configuration.GetValue<string>("Service_OPService"));
opServiceRpc.RegistTracing(configuration.GetValue<string>("Tracing:SystemID"), configuration.GetValue<string>("Tracing:SystemName"), configuration.GetValue<string>("Tracing:Environment"));
Mc.OPService.Client.APIClient.Init(opServiceRpc);
var userconnectServer = new RpcHttpClient(configuration.GetValue<string>("UserConnectServer"));
userconnectServer.RegistTracing(configuration.GetValue<string>("Tracing:SystemID"), configuration.GetValue<string>("Tracing:SystemName"), configuration.GetValue<string>("Tracing:Environment"));
UserConnect.Client.UserConnectService.Init(userconnectServer);
var userServer = new RpcHttpClient(configuration.GetValue<string>("UserCenter"));
userServer.RegistTracing(configuration.GetValue<string>("Tracing:SystemID"), configuration.GetValue<string>("Tracing:SystemName"), configuration.GetValue<string>("Tracing:Environment"));
Mc.ClientUser.Service.Client.APIClient.Init(userServer);
#endregion


var app = builder.Build();

app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true;
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();


app.MapControllerRoute(
    name: "MpPay",
    pattern: "MpPay/{action}",
    defaults: new { controller = "MpPay", action = "Index" }
    );


app.MapControllerRoute(
    name: "invoke",
    pattern: "test/invoke",
    defaults: new { controller = "Invoke", action = "Index" }
    );


app.MapControllerRoute(
    name: "Test",
    pattern: "Test/{action}",
    defaults: new { controller = "Test", action = "Index" }
    );

app.MapControllerRoute(
    name: "Default",
    pattern: "{mid}/{controller}/{action}/{id?}",
    defaults: new { controller = "Pay", action = "Index" }
     );

app.Run();
