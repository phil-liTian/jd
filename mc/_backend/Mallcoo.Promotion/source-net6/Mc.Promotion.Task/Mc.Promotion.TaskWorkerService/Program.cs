using Mallcoo.AspNetCore.Mvc;
using Mallcoo.Extensions.Hosting;
using Mc.Promotion.BaseRepository;
using Mc.Promotion.TaskCore.Repository;
using Mc.Promotion.TaskCore.Service;
using Mc.Promotion.TaskWorkerService;
using Mc.Promotion.TaskWorkerService.PromotionTask;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Net.Http.Headers;
using System.Net.Mime;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true;
});
builder.Services.AddControllers()
    .AddNewtonsoftJson(option =>
    {
        option.SerializerSettings.DateFormatString = "yyyy/MM/dd HH:mm:ss";
        //option.SerializerSettings.ContractResolver = new DefaultContractResolver();
        option.SerializerSettings.ContractResolver = new Newtonsoft.Json.Serialization.DefaultContractResolver();//json
    })
    .AddMvcOptions(options =>
    {
        foreach (var formatter in options.InputFormatters.OfType<NewtonsoftJsonInputFormatter>())
        {
            formatter.SupportedMediaTypes.Add(MediaTypeHeaderValue.Parse(MediaTypeNames.Text.Plain));
            formatter.SupportedMediaTypes.Add(MediaTypeHeaderValue.Parse(MediaTypeNames.Text.Html));
        }
    });

builder.Services.Configure<MvcOptions>(options =>
{
    //options.Filters.Add<CustomConfigAttribute>();
});


builder.Services.AddCors(options =>
{
    options.AddPolicy("Cors",
        builder => builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddServices(builder.Configuration);
builder.Services.InitClient();
builder.Services.AddHostedService<ActivityAutoRefundHost>();
//builder.Services.AddHostedService<AutoExpiredRefundServiceHandle>();
builder.Services.AddHostedService<ActivityAutoExpiredRefundServiceHandle>();
//builder.Services.AddHostedService<ActivityConsumeMQHost>();
builder.Services.AddHostedService<ActivityNotPassHandle>();
builder.Services.AddHostedService<ActivityOrderExpireTaskHandle>();
builder.Services.AddHostedService<ActivityOrderExportHandle>();
builder.Services.AddHostedService<ActivityListExportHandle>();
builder.Services.AddHostedService<ActivityRefundHandle>();
builder.Services.AddHostedService<ActivityRemindHandle>();
builder.Services.AddHostedService<ActivitySendCouponHandle>();
builder.Services.AddHostedService<ActivitySignHandel>();
builder.Services.AddHostedService<ActivityTaskServiceHost>();
builder.Services.AddHostedService<CustomizedRefundHandel>();
builder.Services.AddHostedService<PAAutoCheckHandle>();
builder.Services.AddHostedService<PromotionHandle>();
//builder.Services.AddHostedService<PromotionOldHandle>(); // 20240913 咨询产品后 去掉 消息中心1.0
builder.Services.AddHostedService<PromotionReceiveHandel>();
builder.Services.AddHostedService<PromotionSignHandle>();
builder.Services.AddHostedService<ShopLabelingHandle>();
builder.Services.AddHostedService<ActivityCouponTaskHandle>();
builder.Services.AddHostedService<ActNotifyTaskHandle>();

builder.Services.BuildServiceProvider().GetService<ActivityConsumeMQService>().SubScribeRuleEngine();
builder.Services.BuildServiceProvider().GetService<ActivityRevokeConsumeMQService>().SubScribeRuleEngine();
// 监听券规则变更数据
builder.Services.BuildServiceProvider().GetService<ActivityCouponRuleMQService>().SubScribeRuleEngine();

var app = builder.Build();

app.UseMallcooMvcHandler(options =>
{
    //options.EnableBuffering = true;
});

app.UseCors("Cors");

app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapControllerRoute(
    name: "DefaultApi",
    pattern: "{controller}/{action}/{id?}"
);

app.Run();