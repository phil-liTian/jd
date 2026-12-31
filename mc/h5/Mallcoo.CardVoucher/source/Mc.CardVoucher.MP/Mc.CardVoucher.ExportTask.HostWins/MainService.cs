using Mc.CardVoucher.TaskService;
using Mc.CardVoucher.TaskService.Export;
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

namespace Mc.CardVoucher.ExportTask.HostWins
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

            //统一导出服务
            ExportUnificationHandle.GetInstance.Run();
        }

        protected override void OnStop()
        {
            //预发布不使用服务
            if (ConfigHelper.EnvironmentType == 1) { return; }

            //统一导出服务
            ExportUnificationHandle.GetInstance.Stop();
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
