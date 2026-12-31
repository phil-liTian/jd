using Mc.CardVoucher.TaskService;
using Mc.CardVoucher.TaskService.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.HistoryDataKeepTask.HostWins
{
    class Program
    {
        private static string _path = "D:\\appservice\\service.config\\Mc.CardVoucher.HistoryDataKeepTask\\config.ini";
        private static readonly string _exePath = Assembly.GetExecutingAssembly().Location;
        static void Main(string[] args)
        {
            //程序初始化启动
            Startup.Init();
            IniFileHelper.Init(_path);

            string p1 = (args != null && args.Length > 0) ? args[0] : null;
            Install.InstallInit(_exePath, p1, () =>
            {
                MainService s = new MainService();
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
                ServicesToRun = new ServiceBase[] { new MainService() };
                ServiceBase.Run(ServicesToRun);
            });
        }
    }
}
