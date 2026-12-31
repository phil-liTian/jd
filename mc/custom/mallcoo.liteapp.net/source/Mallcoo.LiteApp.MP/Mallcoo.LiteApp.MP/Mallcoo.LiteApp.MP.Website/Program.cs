using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.MP;
using Mallcoo.AspNetCore.Tracing;
using Mallcoo.AspNetCore.Tracing.Filters;
using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Mp.Repository.lite;
using Mallcoo.LiteApp.MP.Core;
using Mallcoo.LiteApp.MP.Filters;
using Mallcoo.LiteApp.Repository;
using System.Text;
using Mallcoo.Extensions.Configuration.K8S;

var builder = WebApplication.CreateBuilder(args);
builder.InitCustomConfiguration(); // 必须放在CreateBuilder后的首行

// �����롿����è���������
builder.ConfigureMallcooMPHosting(options =>
{
    options.EnableMinThreads = true; // ������С��Ծ�߳��Լ���¼������־
    options.AllowSynchronousIO = true; // ���ݾɰ������ͬ����ȡRequest Body����
    options.MPAuthServiceClientUri = builder.Configuration.GetSection("Service_MPAuth").Get<string>(); // MP��̨�û���Ȩ��ַ
    options.EnableModelBindFromBodyOrForm = true;
});



builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<TracingAttribute>();
})
  .AddNewtonsoftJson(option =>
  {
      option.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
  })
  .AddTextFormatters();

builder.ConfigureMallcooTracing("Tracing"); // appsettings.json����

builder.Services.AddCors(option => option.AddPolicy("Cors", policy => policy
    .AllowAnyHeader()
    .AllowAnyMethod()
    .SetIsOriginAllowed(origin => true)
    .AllowCredentials()));

var services = builder.Services;
services.AddSingleton(services);
var configuration = builder.Configuration;
IOCRegister.InitIOCRegister(services, configuration);
GlobalAppContext.ServiceProvider = services.BuildServiceProvider();
GlobalAppContext.ServicesCollection = services;

builder.Services.AddHttpContextAccessor();

//builder.Services.AddControllersWithViews();

var configContainer = configuration.Get<GlobalConfigContainer>();

GlobalConfigContainerUtil.Init(configContainer);


WebConfig.Init();
DBConfigHelp.Init();


//��Ȩ��½��ʼ��
Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_MPAuth));

//����ƽ̨����
Mc.OPService.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_OpenService));

//Mall Client Service
Mc.Mall.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_Mall));

//�°汾С����վ��
Mallcoo.LiteApp.Manager.LiteApp2.LiteApp2ServiceClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_LiteApp2Service));


//�]��EncodingProvider�ķ���
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

var app = builder.Build();

// �����롿ʹ��è���������
app.UseMallcooMPHandler(options =>
{
    options.EnableBuffering = true; // ֧�ֶ�ζ�ȡRequest Body����

});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

//app.UseStaticHostEnviroment()
app.UseCors("Cors");
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=WxLiteApp}/{action=List}/{id?}"
    );

app.Run();
