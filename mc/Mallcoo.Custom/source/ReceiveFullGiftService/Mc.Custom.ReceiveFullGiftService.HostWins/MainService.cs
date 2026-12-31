using Mc.Custom.ReceiveFullGiftService.Util;
using Quartz;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ReceiveFullGiftService.HostWins
{
    public partial class MainService : ServiceBase
    {
        public MainService()
        {
            InitializeComponent();
        }

        List<IScheduler> schedulers = new List<IScheduler>();
        protected override void OnStart(string[] args)
        {
            Mc.Util.LocalLog.GetInstance.LogInfo($"服务启动");
            //每天01:00执行一次统计
            var schedule = ScheduleHelpler.ExcuteByCron<Job.ReceiveFullGiftServiceJob>("0 0 1 * * ? ");
            //每分钟查询一次手动统计配置，有则执行
            var scheduleEx = ScheduleHelpler.ExcuteByCron<Job.ReceiveFullGiftServiceExJob>("0 * * * * ? ");
            
            //每分钟处理一次撤销核销数据
            var scheduleCancelUse = ScheduleHelpler.ExcuteByCron<Job.ReceiveFullGiftServiceCancelUseJob>("0 * * * * ? ");

            schedulers.Add(schedule);
            schedulers.Add(scheduleEx);
            schedulers.Add(scheduleCancelUse);
        }

        protected override void OnStop()
        {
        }
    }
}
