using Mc.Custom.Service.HostWins;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Service.HostWinsConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            ServiceConfig.Init();
            //new Mc.Custom.Service.HostWins.Job.XTD_ShopDataJob().Execute(null);
            new Mc.Custom.Service.HostWins.Job.WYGroupRefreshMarketingProductRelatedCouponJob().Execute(null);
            Console.ReadLine();
        }
    }
}
