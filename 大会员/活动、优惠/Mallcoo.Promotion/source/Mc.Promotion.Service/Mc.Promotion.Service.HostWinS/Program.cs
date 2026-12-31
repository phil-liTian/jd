using Mc.Promotion.Service.HostCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.HostWinS
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        static void Main()
        {
            ServiceBase[] ServicesToRun;
            ServicesToRun = new ServiceBase[]
            {
                new MainService()
            };
            ServiceBase.Run(ServicesToRun);
            //var host = "http://localhost:9012/";
            //using (Microsoft.Owin.Hosting.WebApp.Start<Startup>(host))
            //{
            //    Console.WriteLine("host:{0}", host);
            //    Console.WriteLine("Press [enter] to quit...");
            //    Console.ReadLine();
            //}
        }
    }
}
