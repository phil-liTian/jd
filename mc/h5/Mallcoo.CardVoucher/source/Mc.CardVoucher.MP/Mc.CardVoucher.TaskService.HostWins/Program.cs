using Mc.CardVoucher.TaskService.Util;
using Mc.MessageCenter.Client;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.HostWins
{
    static class Program
    {
        private static string _path = "D:\\appservice\\service.config\\Mc.CardVoucher.TaskService\\config.ini";
        private static readonly string _exePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        static void Main(string[] args)
        {
            //程序初始化启动
            Startup.Init();
            IniFileHelper.Init(_path);
            
            string p1 = (args != null && args.Length > 0) ? args[0] : null;
            Install.InstallInit(_exePath, p1, () =>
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
            }, () =>
            {
                ServiceBase[] ServicesToRun;
                ServicesToRun = new ServiceBase[] { new Service1() };
                ServiceBase.Run(ServicesToRun);
            });
        }
    }
}
