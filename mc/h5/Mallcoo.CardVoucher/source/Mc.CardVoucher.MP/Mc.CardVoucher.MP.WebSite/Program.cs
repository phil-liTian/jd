using System.Text.Encodings.Web;
using System.Text.Unicode;
using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.MP;
using Mallcoo.Extensions.Configuration.K8S;
using Mc.CardVoucher.MP.WebSite;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.WebEncoders;
using MongoDB.Repository;

var builder = WebApplication.CreateBuilder(args);
builder.InitCustomConfiguration(); // 必须放在CreateBuilder后的首行

// 启用猫酷基础依赖
builder.ConfigureMallcooMPHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    options.AllowSynchronousIO = true; // 兼容旧版组件中同步读取Request Body问题
    options.MPAuthServiceClientUri = builder.Configuration.GetSection("Service_MPAuth").Get<string>(); // MP后台用户授权地址
    //options.NewtonsoftJsonDateTimeFormat = "yyyy'-'MM'-'dd' 'HH':'mm':'ss";
    options.EnableNewtonsoftJson = false;
    options.EnableTracingFilter = false;
    options.EnableModelBindFromBodyOrForm = true;
});
builder.Services.AddCors(options => options.AddPolicy("Cors", policy => policy
    .AllowAnyHeader()
    .AllowAnyMethod()
    .SetIsOriginAllowed(origin => true)
    .AllowCredentials()));

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    })
    .AddTextFormatters();
//builder.Services.AddControllers()
//    .AddNewtonsoftJson(options =>
//    {
//        options.SerializerSettings.Converters.Add(new CustomEnumDefaultValueConverter());
//        options.SerializerSettings.Converters.Add(new CustomNumbericDefaultValueConverter());

//        options.SerializerSettings.Converters.Add(new IsoDateTimeConverter
//        {
//            DateTimeFormat = "yyyy'-'MM'-'dd' 'HH':'mm':'ss"
//        });
//        options.SerializerSettings.ContractResolver = new DefaultContractResolver();
//        options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
//    })
//    .AddTextFormatters();
builder.Services.AddSwaggerGen(c =>
{
    c.CustomSchemaIds(t => t.FullName);
});

builder.Services.Configure<WebEncoderOptions>(options =>
{
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All);
});



builder.Services.Configure<FormOptions>(x =>
{
    //增加表单值的最大数量限制
    x.ValueCountLimit = 10000;
});
builder.Services.AddMvc(options =>
{
    // Set a higher limit if the application legitimately requires it
    options.MaxModelBindingCollectionSize = 10000; // Or whatever number makes sense for your app
});





builder.Services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddRepositoryContainer();
GlobalService.Init();

Mc.MultiMedia.OSS.Client.Core.PubUtil.AddHttpContextAccessor(builder.Services.BuildServiceProvider().GetService<IHttpContextAccessor>());

var app = builder.Build();
// 使用猫酷基础依赖
app.UseMallcooMPHandler(options =>
{
    options.EnableBuffering = true; // 支持多次读取Request Body问题

});
if (app.Environment.IsDevelopment())
{
    app.UseHsts();
    app.UseHttpsRedirection();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();

app.UseRouting();
// 对 UseCors 的调用必须放在 UseRouting 之后，但在 UseAuthorization 之前。
// "Cors"为策略名称，与services.AddCors中的策略名称匹配
app.UseCors("Cors");
app.UseAuthorization();


app.MapAreaControllerRoute("CVRuleTemp_default", "CVRuleTemp", "CVRuleTemp/{controller}/{action}/{id?}", new { action = "Index" });
app.MapDefaultControllerRoute();
app.Run();
