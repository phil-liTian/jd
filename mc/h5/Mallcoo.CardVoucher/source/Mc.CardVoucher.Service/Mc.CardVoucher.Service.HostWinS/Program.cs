using Mc.UniqueCode.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Service.HostWinS
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        static void Main()
        {
            //初始化[Log4本地日志记录工具]
            Mc.Log.Log4Helper.Init();
            if (Environment.UserInteractive)
            {
                MainService ms = new MainService();
                ms.Start(null);
                Console.WriteLine("服务已经启动，请按下 Enter 关闭服务...");
                // 必須要透過 Console.ReadLine(); 先停止程式執行
                // 因為 Windows Service 大多是利用多 Thread 或 Timer 執行長時間的工作
                // 所以雖然主執行緒停止執行了，但服務中的執行緒已經在運行了!
                Console.ReadLine();
                ms.Stop();
                Console.WriteLine("服务已关闭");
            }
            else
            {
                ServiceBase[] ServicesToRun;
                ServicesToRun = new ServiceBase[]
                {
                new MainService()
                };
                ServiceBase.Run(ServicesToRun);
            }
        }
    }
}
