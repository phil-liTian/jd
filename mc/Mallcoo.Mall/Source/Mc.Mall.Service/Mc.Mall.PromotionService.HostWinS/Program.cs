using Mc.Mall.Service.Core;
using Mc.MessageCenter.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.PromotionService.HostWinS
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        static void Main()
        {
            #region Init

            #region 日志初始化
            Mc.Log.Log4Helper.Init();
            #endregion

            #region 消息中心客户端初始化
            string messageServiceClient = ConfigurationManager.AppSettings["Service_MessageCenter"];
            var templateMessageService = new Raven.Rpc.HttpProtocol.RpcHttpClient(messageServiceClient);
            TemplateMessageService.Init(templateMessageService);
            #endregion

            #region 卡券客户端初始化
            //猫酷卡券API
            var rpcClient_CardVoucherService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["SiteDomain_CardVoucherService"]);
            Mc.CardVoucher.Service.Client.APIClient.Init(rpcClient_CardVoucherService);
            #endregion

            #region 卡券客户端初始化2.0
            //猫酷卡券API
            var rpcClient_CardVoucherService2 = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["SiteDomain_CardVoucherService2"]);
            //Mc.CardVoucher.Service.Client.APIClient.Init(rpcClient_CardVoucherService2);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CardVoucherService2);
            #endregion

            #region 支付中心
            //猫酷卡券API
            var rpcClient_PayService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["Service_Pay"]);
            //Mc.CardVoucher.Service.Client.APIClient.Init(rpcClient_CardVoucherService2);
            Mc.PayCenter.Client.PayService.Init(rpcClient_PayService);
            #endregion

            #region 卡券客户端集团券初始化
            var couponthirdClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["Couponthird_Service"]);
            Mc.CouponThird.API.Client.CouponThirdAPIClient.Init(couponthirdClient);
            #endregion

            #region 用户中心客户端初始化
            string userService = ConfigurationManager.AppSettings["SiteDomain_ClientUser_Service"];
            var userServiceRPCClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(userService);
            Mc.ClientUser.Service.Client.APIClient.Init(userServiceRPCClient);
            #endregion

            MQClient.GetClient(ConfigurationManager.AppSettings["RabbitMq_Connection_String"], MQClient.Name);

            #endregion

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
