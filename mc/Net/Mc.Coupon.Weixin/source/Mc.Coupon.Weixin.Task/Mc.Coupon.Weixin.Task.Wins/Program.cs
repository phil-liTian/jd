using System;
using System.Configuration;
using System.ServiceProcess;

namespace Mc.Coupon.Weixin.Task.Wins
{
    class Program
    {
        static void Main()
        {

            #region 日志初始化
            Mc.Log.Log4Helper.Init();
            #endregion

            #region 清结算中心服务初始化
            string settlementServiceClient = ConfigurationManager.AppSettings["Service_Settlement"];
            var settlementService = new Raven.Rpc.HttpProtocol.RpcHttpClient(settlementServiceClient);
            Settlement.Service.Client.APIClient.Init(settlementService);
            #endregion

            #region 微信券渠道初始化
            string wxCouponServiceClient = ConfigurationManager.AppSettings["Service_CouponWX"];
            var wxCouponService = new Raven.Rpc.HttpProtocol.RpcHttpClient(wxCouponServiceClient,timeout:3600000);
            Mc.Coupon.Weixin.WebApi.Client.V1.WxCouponAPIClient.Init(wxCouponService);
            #endregion

            #region 初始化消息队列服务
            MQService.Client.RabbitMQClient.Init(ConfigurationManager.AppSettings["RabbitMq_Connection_String"]);
            #endregion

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
