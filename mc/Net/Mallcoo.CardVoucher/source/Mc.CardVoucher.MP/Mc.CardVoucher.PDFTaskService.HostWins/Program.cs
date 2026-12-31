using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mc.CardVoucher.PDFTaskService.HostWins
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        static void Main()
        {
            //初始化配置系统客户端
            //Mc.Config.Service.Client.ConfigAPIClient.Init(new RpcHttpClient(ConfigHelper.Service_Config));
            ////配置文件存储路径
            //var configPath = "D:\\SystemConfig\\Mc.CardVoucher.TaskService";
            ////创建文件夹
            //Mc.Web.Util.FileHelper.CreateAFolder(configPath);
            ////设置配置文件地址
            //Mc.Config.Service.Client.ConfigAPIClient.FileAddress = configPath + "\\config.json";
            ////初始化配置信息
            //ConfigHelper.Init();
            ////初始化OPService
            //var opServiceRhc = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigHelper.Service_OPService, timeout: 30000);
            //Mc.OPService.Client.APIClient.Init(opServiceRhc);
            if (Environment.UserInteractive)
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
                //Loger.GetInstance.LogInfo("jinu");
                ServiceBase[] ServicesToRun;
                ServicesToRun = new ServiceBase[]
                {
                new Service1()
                };
                ServiceBase.Run(ServicesToRun);
            }

        }
    }
}
