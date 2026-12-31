
using System;
using System.Configuration.Install;
using System.Reflection;
using System.ServiceProcess;
using System.Threading;
namespace ShoppingMall.Task.OrderService.Host
{
    public static class Program
    {
        //exe文件的具体物理位置
        private static readonly string _exePath = Assembly.GetExecutingAssembly().Location;

        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        static void Main(string[] args)
        {
            StartInit.Init();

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
                Service1 s = new Service1();
                s.Start(null);
                Console.WriteLine("服务已经启动，请按下 Enter 关闭服务...");
                // 必須要透過 Console.ReadLine(); 先停止程式執行
                // 因為 Windows Service 大多是利用多 Thread 或 Timer 執行長時間的工作
                // 所以雖然主執行緒停止執行了，但服務中的執行緒已經在運行了!
                Console.ReadLine();
                s.Stop();
                Console.WriteLine("服务已关闭");
            }
            else
            {
                //以服务启动
                ServiceBase[] servicesToRun;
                servicesToRun = new ServiceBase[] { new Service1() };
                ServiceBase.Run(servicesToRun);
            }






//#if DEBUG
//            Thread.Sleep(10000);
//#endif
//            ServiceBase[] ServicesToRun;
//            ServicesToRun = new ServiceBase[] 
//            { 
//                new Service1() 
//            };
//            ServiceBase.Run(ServicesToRun);            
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
