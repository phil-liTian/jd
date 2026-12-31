using Mc.Mall.Entity;
using Mc.Mall.Mp.Console.ActivityConsole;
using Mc.Mall.Mp.Console.Mall;
using Mc.Mall.Mp.Console.PQR;
using Mc.Mall.MP.Repository;
using MongoDB.Driver;
using MongoDB.Repository;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.Mall.Mp.Console
{
    class Program
    {
        /// <summary>
        /// mallservice
        /// </summary>
        public static string SiteDomain_MallService = ConfigurationManager.AppSettings["SiteDomain_MallService"];
        static void Main(string[] args)
        {
            System.Console.WriteLine("按任意键开始操作吾悦业态...");

            System.Console.ReadKey();
            System.Console.WriteLine("");
            var rpcClient_PayService = new RpcHttpClient("http://pay.service.mallcoo.cn/");
            Mc.PayCenter.Client.PayService.Init(rpcClient_PayService);
            //Task.Run(async () => { await WuYueMallCategoryUpdateService.DoUpdate(); });
            //Task.Run(async () => { await ActivityExportService.DoUpdate(); });
            Task.Run(async () => { await ActivityRefundSignService.DoUpdate(); });

            System.Console.ReadLine();
        }


    }

}
