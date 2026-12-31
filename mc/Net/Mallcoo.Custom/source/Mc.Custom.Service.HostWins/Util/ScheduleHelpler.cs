using Quartz;
using Quartz.Impl;
using Quartz.Impl.Triggers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Service.HostWins.Util
{
    public class ScheduleHelpler
    {
        /// <summary>
        /// 时间间隔执行
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="seconds">间隔： 单位 - 秒</param>
        /// <returns></returns>
        public static IScheduler ExecuteInterval<T>(int seconds) where T : IJob
        {
            ISchedulerFactory factory = new StdSchedulerFactory();
            //启动
            IScheduler scheduler = factory.GetScheduler();
            scheduler.Start();

            //描述工作
            IJobDetail jobDetail = JobBuilder.Create<T>().Build();

            //触发器 .StartNow()
            ITrigger trigger = TriggerBuilder.Create().WithSimpleSchedule(x => x.WithIntervalInSeconds(seconds).RepeatForever()).Build();

            //执行
            scheduler.ScheduleJob(jobDetail, trigger);

            return scheduler;
        }

        /// <summary>
        /// 定时执行
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="cronExpression"></param>
        /// <returns></returns>
        public static IScheduler ExcuteByCron<T>(string cronExpression) where T : IJob
        {
            ISchedulerFactory factory = new StdSchedulerFactory();
            //启动
            IScheduler scheduler = factory.GetScheduler();
            scheduler.Start();

            //描述工作
            IJobDetail jobDetail = JobBuilder.Create<T>().Build();

            //触发器
            ICronTrigger trigger = (ICronTrigger)TriggerBuilder.Create()
                .WithCronSchedule(cronExpression)
                .Build();

            //执行
            scheduler.ScheduleJob(jobDetail, trigger);

            return scheduler;
        }
    }
}
