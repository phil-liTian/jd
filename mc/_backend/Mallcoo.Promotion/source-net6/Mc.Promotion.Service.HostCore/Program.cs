using Mallcoo.AspNetCore.Mvc;
using Mc.Promotion.Service.Extensions;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Net.Http.Headers;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json.Serialization;
using System.Net.Mime;
using Mc.Promotion.Service.HostCore.Core;
using Mc.HF.Staging.Client.Extensions;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// 启用猫酷基础依赖
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true;
});

builder.Services.AddControllers()
    .AddNewtonsoftJson(option =>
    {
        option.SerializerSettings.DateFormatString = "yyyy/MM/dd HH:mm:ss";
        //option.SerializerSettings.ContractResolver = new DefaultContractResolver();
        option.SerializerSettings.ContractResolver = new Newtonsoft.Json.Serialization.DefaultContractResolver();//json字符串大小写原样输出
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

//添加跨域
builder.Services.AddCors(options =>
{
    options.AddPolicy("Cors",
        builder => builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Mc Hui Service", Version = "v1" });
    //不加这个，swagger显示页面可能会报错
    options.CustomSchemaIds(t => t.FullName);
});
builder.Services.AddSwaggerGenNewtonsoftSupport();
builder.Services.AddServices(builder.Configuration);
builder.Services.InitClient();
builder.Services.AddStagingService(builder.Configuration);
var app = builder.Build();

app.UseMallcooMvcHandler(options =>
{
    //options.EnableBuffering = true;
    options.EnableDoubleSlashHandler = Mallcoo.Extensions.Hosting.Enums.DoubleSlashHandlerType.ALL;
});
/*if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    *//*app.UseSwaggerUI(options =>
    {
        options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
    });*//*
    app.UseSwaggerUI();
}*/
app.UseRouting();
app.UseSwagger();
app.UseSwaggerUI();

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