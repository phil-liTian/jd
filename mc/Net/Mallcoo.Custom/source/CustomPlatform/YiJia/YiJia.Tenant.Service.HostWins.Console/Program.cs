using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiJia.Tenant.Service.HostWins.Console
{
    class Program
    {
        static void Main(string[] args)
        {
            //调试
            // WeChat.Service.HostWins.JobBusiness.WeChatStatisticsBusiness.AppUserRegisterCount("2019-11-18","2019-11-24").Wait();
            //WeChat.Service.HostWins.JobBusiness.WeChatArticleStatisticsBusiness.WeChatArticleCount("2019-11-14", "2019-11-14").Wait();
            // WeChat.Service.HostWins.JobBusiness.WeChatSourceChannelBusiness.WeChatSourceChannelCount("2019-11-23", "2019-11-23").Wait();
            new YiJia.Tenant.Service.HostWins.Jobs.WeChatStatisticsJob().Execute(null);
            new YiJia.Tenant.Service.HostWins.Jobs.WeChatArticleJob().Execute(null);
            new YiJia.Tenant.Service.HostWins.Jobs.WeChatSourceChannelJob().Execute(null);
            System.Console.WriteLine("Press [enter] to quit...");
            System.Console.ReadLine();
        }
    }
}
