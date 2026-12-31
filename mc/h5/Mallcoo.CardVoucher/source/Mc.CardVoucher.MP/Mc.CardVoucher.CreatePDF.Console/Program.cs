using Mc.CardVoucher.PDFTaskService;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.CreatePDF.Console
{
    class Program
    {
        [DllImport("user32.dll", EntryPoint = "FindWindow")]
        extern static IntPtr FindWindow(string lpClassName, string lpWindowName);
        [DllImport("user32.dll", EntryPoint = "GetSystemMenu")]
        extern static IntPtr GetSystemMenu(IntPtr hWnd, IntPtr bRevert);
        [DllImport("user32.dll", EntryPoint = "RemoveMenu")]
        extern static IntPtr RemoveMenu(IntPtr hMenu, uint uPosition, uint uFlags);
        /// <summary>
        /// 禁用关闭按钮
        /// </summary>
        static void closebtn()
        {
            IntPtr windowHandle = FindWindow(null, "PDF生成控制台,请勿关闭");
            IntPtr closeMenu = GetSystemMenu(windowHandle, IntPtr.Zero);
            uint SC_CLOSE = 0xF060;
            RemoveMenu(closeMenu, SC_CLOSE, 0x0);
        }

        /// <summary>  
        /// 关闭时的事件  
        /// </summary>  
        /// <param name="sender">对象</param>  
        /// <param name="e">参数</param>  
        protected static void CloseConsole(object sender, ConsoleCancelEventArgs e)
        {
            //调用回滚数据
            CreatePDFService pdfSer = new CreatePDFService();
            pdfSer.Call_Queue_Invok();

            Environment.Exit(0);
        }

        static void Main(string[] args)
        {
            System.Console.Title = "PDF生成控制台,请勿关闭";
            closebtn();
            System.Console.CancelKeyPress += new ConsoleCancelEventHandler(CloseConsole);


            // 初始化配置系统客户端
            Mc.Config.Service.Client.ConfigAPIClient.Init(new RpcHttpClient(ConfigHelper.Service_Config));
            Mc.Config.Service.Client.ConfigAPIClient.FileAddress = AppDomain.CurrentDomain.BaseDirectory + "config.json";
            CreatePDFService pdfSer = new CreatePDFService();
            //pdfSer.Start().Wait();
            //多线程调用
            System.Console.WriteLine("持续生成PDF过程中,请勿关闭");
            System.Console.WriteLine("退出请按 Ctrl+C ");

            bool newMutexCreated = true;
            using (new System.Threading.Mutex(true,System.Reflection.Assembly.GetExecutingAssembly().FullName, out newMutexCreated))
            {
                if (newMutexCreated)
                {
                    //pdfSer.GeneratePDFStart();
                    pdfSer.Invok_Sync();
                }
                else
                {
                    System.Environment.Exit(0);
                }
            }

            //单 pdfSer.CreatePDFRun();


            //初始化OPService
            //var opServiceRhc = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigHelper.Service_OPService, timeout: 40000);
            //Mc.OPService.Client.APIClient.Init(opServiceRhc);

            //Mc.CardVoucher.TaskService.GenerateQrCodeHandle.GetInstance.Run();//生成二维码

            System.Console.WriteLine("持续生成PDF过程中,请勿关闭");
            System.Console.ReadLine();
        }
    }
}
