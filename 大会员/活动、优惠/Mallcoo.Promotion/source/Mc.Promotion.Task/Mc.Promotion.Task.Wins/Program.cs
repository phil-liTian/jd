using Mc.MessageCenter.Client;
using Mc.Promotion.Task.Core;
using Mc.Promotion.Task.Service;
using System;
using System.Configuration;
using System.ServiceProcess;

namespace Mc.Promotion.Task.Wins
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

            ConfigHelper.Init();

            #region 消息中心客户端初始化
            string messageServiceClient = ConfigurationManager.AppSettings["Service_MessageCenter"];
            var templateMessageService = new Raven.Rpc.HttpProtocol.RpcHttpClient(messageServiceClient);
            TemplateMessageService.Init(templateMessageService);
            #endregion

            #region 消息中心客户端初始化2.0
            string messageServiceClient2 = ConfigurationManager.AppSettings["Service_MessageCenter2"];
            var templateMessageService2 = new Raven.Rpc.HttpProtocol.RpcHttpClient(messageServiceClient2);
            Mc.MessageCenter2.Client.MessageService.Init(templateMessageService2);
            #endregion

            #region 卡券客户端初始化2.0
            //猫酷卡券API
            var rpcClient_CardVoucherService2 = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["SiteDomain_CardVoucherService2"]);
            Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CardVoucherService2);
            #endregion

            #region 支付中心
            //猫酷卡券API
            var rpcClient_PayService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["Service_Pay"]);
            Mc.PayCenter.Client.PayService.Init(rpcClient_PayService);
            #endregion

            #region 用户中心客户端初始化
            string userService = ConfigurationManager.AppSettings["SiteDomain_ClientUser_Service"];
            var userServiceRPCClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(userService);
            Mc.ClientUser.Service.Client.APIClient.Init(userServiceRPCClient);
            #endregion

            #region 资格优惠
            var commpageClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["ParkDiscount_Service"]);
            Mc.Park.DiscountService.Client.ServiceClient.Init(commpageClient);
            #endregion

            #region 优惠核心
            var discountCoreClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["Park_Discount"]);
            Mc.Park.DiscountCore.Client.ServiceClient.Init(discountCoreClient);
            #endregion

            MQClient.GetClient(ConfigurationManager.AppSettings["RabbitMq_Connection_String"], MQClient.Name);
            
            if (Environment.UserInteractive)
            {
                MainService s = new MainService();
                s.Start(null);
                Console.WriteLine("服务已经启动，请按下 Enter 关闭服务...");
                Console.ReadLine();
                s.Stop();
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
