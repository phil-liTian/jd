// See https://aka.ms/new-console-template for more information
using Mallcoo.Extensions.Hosting;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using ShoppingMall.CMS.Service.HostWeb;
using ShoppingMall.ConsoleFlush.Core;
using ShoppingMall.Repository;

var builder = WebApplication.CreateBuilder(args);

// Build configuration
var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory) // Set the base path for the configuration files
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

builder.ConfigureMallcooHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    options.AllowSynchronousIO = true; // 兼容旧版组件中同步读取Request Body问题
});

Console.WriteLine("Hello, World!");

builder.Services.AddRepositoryContainer("ShoppingMall.Open.Repository");
builder.Services.AddRepositoryContainer("ShoppingMall.CMS.Repository");
builder.Services.AddRepositoryContainer("ShoppingMall.General");
builder.Services.AddRepositoryContainer("ShoppingMall.ThirdParty.Service");
builder.Services.InitGlobalService();

foreach (var item in configuration.GetChildren())
{
    System.Configuration.ConfigurationManager.AppSettings.Set(item.Key, item.Value);
}

string s = System.Configuration.ConfigurationManager.AppSettings["MongoDB_Mallcoo"];

//var app = builder.Build();

// 使用猫酷基础依赖
//app.UseMallcooHandler(options =>
//{
//    options.EnableBuffering = true; // 支持多次读取Request Body问题

//});



//启动刷数据入口
ConsoleUtil.Main();