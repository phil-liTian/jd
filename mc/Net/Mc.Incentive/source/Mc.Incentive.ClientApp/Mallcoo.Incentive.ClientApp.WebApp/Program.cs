using Mallcoo.AspNetCore.Mobile.Hybrid;
using Mallcoo.Incentive.ClientApp.Repository;
using Mc.Incentive.ClientApp.Service.Redis;
using Mc.Incentive.ClientApp.WebApp;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// 启用猫酷基础依赖
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    options.EnableModelBindFromBodyOrForm = true;
    options.AllowSynchronousIO = true; // 兼容旧版组件中同步读取Request Body问题，不建议
    options.EnableCors = true; // 启用跨域配置，默认不启用（需要在UseMallcooMvcHandler中添加启用使用）
});

// Add services to the container.

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Mallcoo Incentive Web & Api", Version = "v1" });

    //不加这个，swagger显示页面可能会报错，主要是旧版的路由重复问题
    c.CustomSchemaIds(t => t.FullName);
});
builder.Services.TryAddSingleton<LockAsync_Redis>();
builder.Services.AddRepositoryContainer();
builder.Services.InitGlobalService();

var app = builder.Build();
// 使用猫酷基础依赖
app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true; // 支持多次读取Request Body问题
});
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStaticFiles();

app.UseRouting();
// 对 UseCors 的调用必须放在 UseRouting 之后，但在 UseAuthorization 之前。
// "Cors"为策略名称，与services.AddCors中的策略名称匹配
app.UseCors("Cors");
app.UseAuthorization();

app.MapControllerRoute("Default", "{mid}/{controller=IncentiveInfo}/{action=Index}/{id?}");
app.MapControllerRoute("TestApi", "Test/{action}/{id?}");
app.MapAreaControllerRoute("DefaultApi", "API", "api/{controller}/{action}/{id?}");

app.MapDefaultControllerRoute();
//app.MapForwarder("/{**catch-all}", app.Configuration["ProxyTo"]).Add(static builder => ((RouteEndpointBuilder)builder).Order = int.MaxValue);

app.Run();
