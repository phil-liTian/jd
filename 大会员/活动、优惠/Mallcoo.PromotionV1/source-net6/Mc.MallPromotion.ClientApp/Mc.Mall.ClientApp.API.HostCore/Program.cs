using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mobile.Api;
using Mc.Mall.ClientApp.API.HostCore.Config;
using Mc.Mall.ClientApp.API.HostCore.Filter;
using Mc.Mall.ClientApp.Service.Extensions;
using Mc.Mobile.API.Util;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Net.Http.Headers;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using System.Net.Mime;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);

// 启用猫酷基础依赖
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志

    // options.EnableThreadPoolInfoLog= true; // 启用线程日志（日志间隔时间为WriteThreadPoolInfoInMilliseconds）
    // options.AllowSynchronousIO= true; // 兼容旧版组件中同步读取Request Body问题，不建议
    // options.EnableTracing= true; // 启用Tracing日志组件，默认启用
    // options.SectionNameForTracing = ""; // tracing配置名称，默认“Tracing”
    // options.EnableTracingFilter = true; // 启用全局 TracingFilter，默认启用
    // options.EnableGlobalFilter = true; // 启用全局 GlobalConfigAttribute，默认启用
    // options.EnableExceptionFilter = true; // 启用全局 CustomExceptionAttribute，默认启用
    // options.EnableUserToken = true; // 启用Mc.Mobile.API.Util 中用户登录，默认启用
    // options.SectionNameForUserToken = ""; // UserToken配置Key名称(默认"UserTokenCache")
    // options.EnableCors = true; // 启用跨域配置，默认不启用（需要在UseMallcooMvcHandler中添加启用使用）
});

// Add services to the container.
builder.Services.AddControllers(options =>
{
    options.Filters.Add<GlobalExceptionFilter>();
})
    .ConfigureApiBehaviorOptions(options =>
    {
        // WARNING!!! 兼容旧版（不使用Model参数校验）（如：请求参数中枚举值不存在，则会返回400错误）
        options.SuppressModelStateInvalidFilter = true;
    })
    .AddNewtonsoftJson(option =>
    {
        option.SerializerSettings.DateFormatString = "yyyy/MM/dd HH:mm:ss";
        //option.SerializerSettings.Converters.Add(new StringEnumConverter());
        option.SerializerSettings.ContractResolver = new Newtonsoft.Json.Serialization.DefaultContractResolver();//json字符串大小写原样输出        
        option.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    })
    .AddMvcOptions(options =>
    {
        foreach (var formatter in options.InputFormatters.OfType<NewtonsoftJsonInputFormatter>())
        {
            formatter.SupportedMediaTypes.Add(MediaTypeHeaderValue.Parse(MediaTypeNames.Text.Plain));
            formatter.SupportedMediaTypes.Add(MediaTypeHeaderValue.Parse(MediaTypeNames.Text.Html));
        }
    })
    .AddTextFormatters();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Mc Hui API", Version = "v1" });
    //不加这个，swagger显示页面可能会报错
    options.CustomSchemaIds(t => t.FullName);
});

builder.Services.AddServices(builder.Configuration);
builder.Services.InitClient();

builder.Services.AddCors(cor =>
{
    var cors = Mc.Mall.ClientApp.API.HostCore.Util.WebConfig.CorsUrls.Split(",");
    cor.AddPolicy("Cors", policy =>
     {
         policy.WithOrigins(cors.ToArray())
         .AllowAnyHeader()
         .AllowAnyMethod()
         .AllowCredentials();
     });
});

var app = builder.Build();

app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true;// 支持多次读取Request Body问题
    //options.EnableCors = true;    
});

// Configure the HTTP request pipeline.
/*if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
    });
}*/
/*app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
});*/

app.UseStaticFiles();

//app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("Cors");

app.UseAuthorization();

app.MapControllers();

app.MapControllerRoute(
    name: "DefaultApi",
    pattern: "{controller}/{action}/{id?}"
);

app.Run();