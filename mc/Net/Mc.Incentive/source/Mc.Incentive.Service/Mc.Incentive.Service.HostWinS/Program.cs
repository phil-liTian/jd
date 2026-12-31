using Mc.Incentive.Service.HostCore;
using Mc.Incentive.Service.HostWins;
using System;
using System.Collections.Generic;
using System.Configuration.Install;
using System.Linq;
using System.Reflection;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.HostWinS
{
    class Program
    {
        private static readonly string _exePath = Assembly.GetExecutingAssembly().Location;
        /// <summary>
        /// 应用程序主入口
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            string p1 = (args != null && args.Length > 0) ? args[0] : null;
            if (p1 == "i")
            {
                //安装windows服务
                InstallMe();
            }
            else if (p1 == "u")
            {
                //卸载windows服务
                UninstallMe();
            }
            else if (p1 == "c")
            {
                var host = "http://localhost:9529/";
                using (Microsoft.Owin.Hosting.WebApp.Start<Startup>(host))
                {
                    Console.WriteLine("host:{0}", host);
                    Console.WriteLine("Press [enter] to quit...");
                    Console.ReadLine();
                }
            }
            else
            {
                //以服务启动
                ServiceBase[] servicesToRun;
                servicesToRun = new ServiceBase[] { new MainService() };
                ServiceBase.Run(servicesToRun);
            }
        }

        private static bool InstallMe()
        {
            try
            {
                ManagedInstallerClass.InstallHelper(new string[] { _exePath });
            }
            catch
            {
                return false;
            }
            return true;
        }

        private static bool UninstallMe()
        {
            try
            {
                ManagedInstallerClass.InstallHelper(new string[] { "/u", _exePath });
            }
            catch
            {
                return false;
            }
            return true;
        }
    }
}
