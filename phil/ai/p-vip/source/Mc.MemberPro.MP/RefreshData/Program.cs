// See https://aka.ms/new-console-template for more information

using Mc.MemberPro.MP.Service.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RefreshData.Core;
using RefreshData.DataMigration;

var config = new ConfigurationBuilder().AddJsonFile(("appsettings.json")).Build();
foreach (var item in config.GetChildren())
{
    if (string.IsNullOrWhiteSpace(item.Value))
    {
        continue;
    }
    System.Configuration.ConfigurationManager.AppSettings[item.Key] = item.Value;
}

IServiceCollection Services = new ServiceCollection();

Services.ServiceClientInit();
Services.AddSingleton<DataMigrationClearFlush>();
Services.AddSingleton<DataMigrationFlush>();



Services.AddBasicService();

var provider = Services.BuildServiceProvider();



Console.WriteLine("欢迎使用付费会员刷数据程序，请按照提示操作");
Console.WriteLine("刷新没有唯一码的兑换码数据请输入 1 ");
Console.WriteLine("付费会员数据迁移请输入 2 ");
Console.WriteLine("付费会员数据迁移清理请输入 3 ");
Console.Write("请输入数字：");
int num = int.Parse(Console.ReadLine());

switch (num)
{
    case 1:
        //UCodeFlush.GetInstance.Start().Wait();
        break;
    case 2:
        DataMigrationFlush migrationFlush = provider.GetService<DataMigrationFlush>();
        migrationFlush.Start().Wait();
        break;
    case 3:
        DataMigrationClearFlush clearFlush = provider.GetService<DataMigrationClearFlush>();
        clearFlush.Start().Wait();
        break;
    default:
        Console.WriteLine("未找到对应数字的任何逻辑，请重新启动程序");
        break;
}

Console.WriteLine("程序执行完成，按回车可结束本程序");
Console.ReadLine();
