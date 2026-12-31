using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mobile.Web;
using Mc.MemberPro.ClientApp.Service.Core;
using Mc.MemberPro.ClientApp.WebSite.Core;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// 启用猫酷基础依赖
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    options.EnableModelBindFromBodyOrForm = true;
    // options.EnableThreadPoolInfoLog= true; // 启用线程日志（日志间隔时间为WriteThreadPoolInfoInMilliseconds）
    options.AllowSynchronousIO= true; // 兼容旧版组件中同步读取Request Body问题，不建议
    options.EnableCors = true; // 启用跨域配置，默认不启用（需要在UseMallcooMvcHandler中添加启用使用）
});

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddSystemWebAdapters();
builder.Services.AddHttpForwarder();

// Add services to the container.
builder.Services.AddControllersWithViews()
    .ConfigureApiBehaviorOptions(options =>
    {
        // WARNING!!! 兼容旧版（不使用Model参数校验）（如：请求参数中枚举值不存在，则会返回400错误）
        options.SuppressModelStateInvalidFilter = true;
    })
  .AddNewtonsoftJson(options =>
  {
      // 修改时间的序列化方式
      options.SerializerSettings.Converters.Add(new IsoDateTimeConverter() { DateTimeFormat = "yyyy/MM/dd HH:mm:ss" });
      options.SerializerSettings.ContractResolver = new DefaultContractResolver();
      options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
  })
  .AddTextFormatters();

builder.Services.AddCors(option => option.AddPolicy("Cors", policy => policy
    .AllowAnyHeader()
    .AllowAnyMethod()
.AllowAnyOrigin()));

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Mallcoo MemberPro Client Web & Api", Version = "v1" });

    //不加这个，swagger显示页面可能会报错，主要是旧版的路由重复问题
    c.CustomSchemaIds(t => t.FullName);
});

//Service和Repository依赖注入
builder.Services.AddBasicService();
//接口客户端初始化
builder.Services.ShardServiceClientInit();


var app = builder.Build();

app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true;
    options.EnableCors = true;
    options.EnableWebOptimizer = true; // 启用 CSS 和 JavaScript 自动压缩，默认启用
    options.EnableFileAuthRedirect = true;
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");

    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseStaticFiles();

app.UseRouting();
// 对 UseCors 的调用必须放在 UseRouting 之后，但在 UseAuthorization 之前。
// "Cors"为策略名称，与services.AddCors中的策略名称匹配
app.UseCors("Cors");
app.UseAuthorization();
app.UseSystemWebAdapters();

app.MapRazorPages();

app.MapControllerRoute("Default", "{mid}/{controller=Home}/{action=Index}/{id?}", defaults: new { Controller = "Home", Action = "Index" });
app.MapControllerRoute("TestApi", "Test/{action}/{id?}");
app.MapAreaControllerRoute("DefaultApi", "API", "api/{controller}/{action}/{id?}");

app.MapDefaultControllerRoute();


app.Run();
