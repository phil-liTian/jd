// See https://aka.ms/new-console-template for more information
using Mc.Incentive.RefreshData.Flush;
using Mc.Incentive.Task.Service;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MongoDB.Repository;

var services = new ServiceCollection();
services.AddLogging(configure => configure.AddConsole()).AddRepositoryContainer();

IConfiguration config = new ConfigurationBuilder()
           .SetBasePath(Directory.GetCurrentDirectory())
           .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
           .AddEnvironmentVariables()
           .AddCommandLine(args)
           .Build();
Mallcoo.AspNetCore.ConfigurationManager.Of(config);

Console.WriteLine("Hello, World!");

Console.WriteLine("请确认是否要开始处理数据，如果确认要处理，请输入“ok”后按回车");
bool isOk = true;
string text = Console.ReadLine();
if (string.IsNullOrWhiteSpace(text) || !"ok".Equals(text, StringComparison.OrdinalIgnoreCase))
{
    isOk = false;
}


if (!isOk)
{
    Console.WriteLine("程序启动失败，请重新打开程序，按照提示输入");
    Console.ReadLine();
    return;
}

//Console.WriteLine("开始执行：刷新集团满赠基础规则表, 时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
//IncentiveBaseRuleService.GetInstance.RefreshFieldsForLevelTypeAndJoinMallListAsync().Wait();
//Console.WriteLine("执行结束：刷新集团满赠基础规则表, 时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));

//Console.WriteLine("开始执行：刷新集团满赠订单表, 时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
//IncentiveOrderService.GetInstance.RefreshFieldsForLevelTypeAndMallNameAsync().Wait();
//Console.WriteLine("执行结束：刷新集团满赠订单表, 时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));


//订单子表MallID补全
await OrderItemMallIDFlush.GetInstance.Flush();


Console.ReadLine();
