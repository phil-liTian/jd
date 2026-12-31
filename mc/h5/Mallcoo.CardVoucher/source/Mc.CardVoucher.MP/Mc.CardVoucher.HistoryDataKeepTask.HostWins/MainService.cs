using Mc.CardVoucher.TaskService;
using Mc.CardVoucher.TaskService.HistoryDataKeep;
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

namespace Mc.CardVoucher.HistoryDataKeepTask.HostWins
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

            //大数据表切割留存任务
            DataKeepHandle.GetInstance.Run();
        }

        protected override void OnStop()
        {
            //预发布不使用服务
            if (ConfigHelper.EnvironmentType == 1) { return; }

            //大数据表切割留存任务
            DataKeepHandle.GetInstance.Stop();
        }

        public void Start(string[] args)
        {
            this.OnStart(args);
        }
    }
}
