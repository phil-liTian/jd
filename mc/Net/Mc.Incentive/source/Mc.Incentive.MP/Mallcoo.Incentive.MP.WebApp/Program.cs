using Mallcoo.AspNetCore.MP;
using Mc.Incentive.MP.WebSite;
using Microsoft.AspNetCore.Http.Features;
using MongoDB.Repository;

var builder = WebApplication.CreateBuilder(args);
builder.ConfigureMallcooMPHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    // options.EnableThreadPoolInfoLog = true; // 启用线程日志（日志间隔时间为WriteThreadPoolInfoInMilliseconds）
    options.AllowSynchronousIO = true; // 兼容旧版组件中同步读取Request Body问题，不建议
    // options.MPAuthServiceClientUri = builder.Configuration.GetSection("CMSAuthService").Get<string>();
    options.MPAuthServiceClientUri = builder.Configuration.GetSection("Service_MPAuth").Get<string>();
});

builder.Services.Configure<FormOptions>(options =>
{
    options.ValueCountLimit = 104857600;
});
builder.Services.AddMvc(options =>
{
    options.MaxModelBindingCollectionSize = 10240;
});

// Add services to the container.

builder.Services.AddRepositoryContainer();
builder.Services.InitGlobalService();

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
}

app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapAreaControllerRoute(
    "GroupAreas",
    "Group",
    "Group/{controller}/{action}/{id?}",
    defaults: new { areas = "Group", controller = "Incentive", action = "List" }
);
app.MapDefaultControllerRoute();

app.Run();
