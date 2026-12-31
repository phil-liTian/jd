using Mc.CardVoucher.TaskService;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Host.Test
{
    class Program
    {
        static void Main(string[] args)
        {
            //初始化配置系统客户端
            Mc.Config.Service.Client.ConfigAPIClient.Init(new RpcHttpClient(ConfigHelper.Service_Config));
            Mc.Config.Service.Client.ConfigAPIClient.FileAddress = AppDomain.CurrentDomain.BaseDirectory + "config.json";

            //初始化OPService
            var opServiceRhc = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigHelper.Service_OPService,timeout:30000);
            //opServiceRhc.RegistTracing();
            Mc.OPService.Client.APIClient.Init(opServiceRhc);

            //ExportService es = new ExportService();
            //es.Start().Start();

            Mc.CardVoucher.TaskService.GenerateQrCodeHandle.GetInstance.Run();//生成二维码
            //GenerateQRCodeService codeSer = new GenerateQRCodeService();
            //codeSer.Invok();

            //GeneratePDFService pdfSe = new GeneratePDFService();
            //pdfSe.Start().Wait();

            //CouponExpiredService ces = new CouponExpiredService();
            //ces.Start().Wait();




            Console.WriteLine("执行成功");
            Console.ReadLine();
        }
    }
}
