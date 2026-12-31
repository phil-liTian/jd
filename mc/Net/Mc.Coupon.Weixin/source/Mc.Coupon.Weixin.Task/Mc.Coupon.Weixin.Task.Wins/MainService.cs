using Mc.Coupon.Weixin.Task.Service.CardVocherRule;
using Mc.Coupon.Weixin.Task.Service.Coupon;
using Mc.Coupon.Weixin.Task.Service.DownloadTask;
using Mc.Coupon.Weixin.Task.Service.OccupyOrderTask;
using Mc.Coupon.Weixin.Task.Service.UseNotice;
using System.ServiceProcess;

namespace Mc.Coupon.Weixin.Task.Wins
{
    public partial class MainService : ServiceBase
    {
        public MainService()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            //预生产访问的是生产数据库，可能导致数据有问题，所以在预生产中不执行此服务
            if (System.Configuration.ConfigurationManager.AppSettings["EnvironmentType"] == "1")
            {
                return;
            }
            CardVocherRuleHander.GetInstance.Run();
            System.Console.WriteLine("CardVocherRuleHander.GetInstance.Run()");
            CouponUseDetailHander.GetInstance.Run();
            System.Console.WriteLine("CouponUseDetailHander.GetInstance.Run()");
            DownloadTaskHander.GetInstance.Run();
            System.Console.WriteLine("DownloadTaskHander.GetInstance.Run()");
            OccupyOrderHandle.GetInstance.Run();
            System.Console.WriteLine("OccupyOrderHandle.GetInstance.Run()");
            UseNoticeTaskHandle.GetInstance.Run();
            System.Console.WriteLine("UseNoticeTaskHandle.GetInstance.Run()");
        }

        protected override void OnStop()
        {
            //预生产访问的是生产数据库，可能导致数据有问题，所以在预生产中不执行此服务
            if (System.Configuration.ConfigurationManager.AppSettings["EnvironmentType"] == "1")
            {
                return;
            }
            CardVocherRuleHander.GetInstance.Stop();
            CouponUseDetailHander.GetInstance.Stop();
            DownloadTaskHander.GetInstance.Stop();
            OccupyOrderHandle.GetInstance.Stop();
            UseNoticeTaskHandle.GetInstance.Stop();
        }

        public void Start(string[] args)
        {
            this.OnStart(args);
        }

        public new void Stop()
        {
            this.OnStop();
        }
    }
}
