using Mallcoo.AspNetCore.ModelBinder;
using Mallcoo.AspNetCore.MP;
using Mc.MemberPro.MP.Service.Core;
using Mc.MemberPro.MP.WebSite.Core;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// 启用猫酷基础依赖
builder.ConfigureMallcooMPHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    // options.EnableThreadPoolInfoLog = true; // 启用线程日志（日志间隔时间为WriteThreadPoolInfoInMilliseconds）
    options.AllowSynchronousIO = true; // 兼容旧版组件中同步读取Request Body问题，不建议
    options.MPAuthServiceClientUri = builder.Configuration.GetSection("Service_MPAuth").Get<string>();
});
builder.Services.AddControllers(options =>
{
    options.ModelBinderProviders.InsertBodyOrDefaultBinding();
});

// Add services to the container.

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Mallcoo MemberPro MP Web & Api", Version = "v1" });

    //不加这个，swagger显示页面可能会报错，主要是旧版的路由重复问题
    c.CustomSchemaIds(t => t.FullName);
});

builder.Services.ServiceClientInit();

builder.Services.AddBasicService();

//跨域
builder.Services.AddCors(option => option.AddPolicy("Cors", policy => policy
    .AllowAnyHeader()
    .AllowAnyMethod()
    .SetIsOriginAllowed(origin => true)
    .AllowCredentials()));

var app = builder.Build();
// 使用猫酷基础依赖
app.UseMallcooMPHandler(options =>
{
    options.EnableBuffering = true; // 支持多次读取Request Body问题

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

app.UseCors("Cors");

app.UseAuthorization();

app.MapAreaControllerRoute(
    "ApiAreas",
    "api",
    "api/{controller}/{action}/{id?}",
    defaults: new { areas = "api", controller = "MemberPlusPrivilegeAPI", action = "Edit" }
);

app.MapDefaultControllerRoute();

app.Run();
