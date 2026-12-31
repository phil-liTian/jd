using Mc.Custom.ConsumeCoupon.Service.Util;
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

namespace Mc.Custom.ConsumeCoupon.Service
{
    public partial class MainService : ServiceBase
    {
        public MainService()
        {
            InitializeComponent();
        }

        List<IScheduler> schedulers = new List<IScheduler>();

        public void Start(string[] args)
        {
            OnStart(args);
        }

        protected override void OnStart(string[] args)
        {
            Mc.Util.LocalLog.GetInstance.LogInfo($"服务启动");
            //var schedule = ScheduleHelpler.ExecuteInterval<Job.CDRHConsumeCouponJob>(5);
            //schedulers.Add(schedule);
            //每天08:00执行一次统计
            var schedule = ScheduleHelpler.ExcuteByCron<Job.CDRHComsumeCouponJob>("0 0 8 1/1 * ? ");
            schedulers.Add(schedule);
            //每2分钟查询一次手动统计配置，有则执行
            var scheduleEx = ScheduleHelpler.ExcuteByCron<Job.CDRHComsumeCouponExJob>("0 0/2 * * * ? ");
            schedulers.Add(scheduleEx);
            //debug
            //var schedule = ScheduleHelpler.ExcuteByCron<Job.CDRHComsumeCouponJob>("0 15 * * * ? *");
            //schedulers.Add(schedule);
            //var schedule = await ScheduleHelpler.ExcuteByCron<TestJob>("0/5 * * * * ? ");
            //schedulers.Add(schedule);
        }

        protected override void OnStop()
        {
        }
    }
}
