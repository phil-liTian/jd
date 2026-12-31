using Mc.CardVoucher.TaskService;
using Mc.CardVoucher.TaskService.MPPutInCoupon;
using Mc.CardVoucher.TaskService.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MPSendTask.HostWins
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

            //批量发券
            MPSendCouponHandle.GetInstance.Run();
            //BI 用户拉取服务
            ImportBIMPPutInCouponUserInfoHandle.GetInstance.Run();
            //后台发券 - 推送到hangfire中去的失败任务重试
            MPSendRequestTaskRetryHandle.GetInstance.Run();
        }

        protected override void OnStop()
        {
            //预发布不使用服务
            if (ConfigHelper.EnvironmentType == 1) { return; }

            //批量发券
            MPSendCouponHandle.GetInstance.Stop();
            //BI 用户拉取服务
            ImportBIMPPutInCouponUserInfoHandle.GetInstance.Stop();
            //后台发券 - 推送到hangfire中去的失败任务重试
            MPSendRequestTaskRetryHandle.GetInstance.Stop();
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
