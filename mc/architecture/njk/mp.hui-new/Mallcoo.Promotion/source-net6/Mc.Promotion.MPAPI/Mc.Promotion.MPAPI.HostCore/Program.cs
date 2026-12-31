using Mallcoo.AspNetCore.MP;
using Mallcoo.AspNetCore.Tracing;
using Mallcoo.Extensions.Hosting;
using Mc.Promotion.MPAPI.ContractModel.Swagger;
using Mc.Promotion.MPAPI.HostCore.Core;
using Mc.Promotion.MPAPI.Service.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Net.Http.Headers;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Raven.Rpc.Tracing.WebHost;
using System.Net.Mime;

var builder = WebApplication.CreateBuilder(args);

// 启用猫酷基础依赖
builder.ConfigureMallcooMPHosting(options =>
{
    options.EnableMinThreads = true;
    options.EnableTracingFilter = true;
});

/*builder.Services.AddControllersWithViews().AddJsonOptions(options => {
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
});*/


builder.Services.AddControllers()
    .AddNewtonsoftJson(option =>
    {
        option.SerializerSettings.DateFormatString = "yyyy/MM/dd HH:mm:ss";
        //option.SerializerSettings.ContractResolver = new DefaultContractResolver();
        option.SerializerSettings.ContractResolver = new Newtonsoft.Json.Serialization.DefaultContractResolver();//json字符串大小写原样输出
        //option.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    })
    .AddMvcOptions(options =>
    {
        foreach (var formatter in options.InputFormatters.OfType<NewtonsoftJsonInputFormatter>())
        {
            formatter.SupportedMediaTypes.Add(MediaTypeHeaderValue.Parse(MediaTypeNames.Text.Plain));
            formatter.SupportedMediaTypes.Add(MediaTypeHeaderValue.Parse(MediaTypeNames.Text.Html));
        }
    })
    ;
//builder.ConfigureMallcooTracing("Tracing");
builder.Services.Configure<MvcOptions>(options =>
{
    //options.Filters.Add<CustomConfigAttribute>();
});

//添加跨域
builder.Services.AddCors(options =>
{
    options.AddPolicy("Cors",
        builder => builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "MP_Hui", Version = "v1" });
    //不加这个，swagger显示页面可能会报错
    options.CustomSchemaIds(t => t.FullName);
});
//builder.Services.AddHttpContextAccessor();
#region 注册Swagger
builder.Services.AddSwaggerService();
#endregion

builder.Services.AddServices(builder.Configuration);
builder.Services.InitClient();

builder.Services.AddHttpContextAccessor();
var app = builder.Build();
app.UseMallcooMPHandler(options =>
{
    //options.EnableBuffering = true;
    options.EnableDoubleSlashHandler = Mallcoo.Extensions.Hosting.Enums.DoubleSlashHandlerType.ALL;
});

#region 启用Swagger
//app.UseSwaggerService(proxy: WebConfig.SwaggerSetting_Proxy);
#endregion
app.UseRouting();
/*app.UseSwagger();
app.UseSwaggerUI();*/


/*app.UseHsts();*/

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
