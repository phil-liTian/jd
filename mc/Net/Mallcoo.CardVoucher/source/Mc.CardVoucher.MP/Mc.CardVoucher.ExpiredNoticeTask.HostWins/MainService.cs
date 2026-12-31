using Mc.CardVoucher.TaskService;
using Mc.CardVoucher.TaskService.ExpiredNotice;
using Mc.CardVoucher.TaskService.Util;
using System.ServiceProcess;

namespace Mc.CardVoucher.ExpiredNoticeTask.HostWins
{
    partial class MainService : ServiceBase
    {
        public MainService()
        {
            this.ServiceName = IniFileHelper.ReadFile("ServiceName");
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            //预发布不使用服务
            if (ConfigHelper.EnvironmentType == 1) { return; }

            //券自动过期任务
            CouponExpiredNoticeHandle.GetInstance.Run();
        }

        protected override void OnStop()
        {
            //预发布不使用服务
            if (ConfigHelper.EnvironmentType == 1) { return; }

            //券自动过期任务
            CouponExpiredNoticeHandle.GetInstance.Stop();
        }

        public void Start(string[] args)
        {
            this.OnStart(args);
        }
    }
}
