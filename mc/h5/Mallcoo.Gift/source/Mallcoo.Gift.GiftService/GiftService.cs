using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Collections.Specialized;
using System.Text;
using System.Threading.Tasks;
using Quartz;
using Quartz.Impl;
using Quartz.Impl.Triggers;

namespace Mallcoo.Gift.GiftService
{
    public partial class GiftService : ServiceBase
    {
        private static readonly ISchedulerFactory schedFact = new StdSchedulerFactory(GetProperties());//
        private static IScheduler sched = schedFact.GetScheduler();
        log4net.ILog log = log4net.LogManager.GetLogger("");

        public GiftService()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            sched.Start();

            log.Error("礼品服务开启");

            // 返还券库存服务
            IJobDetail returnStockJob = JobBuilder.Create<ReturnStockJob>().WithIdentity("ReturnStockJob", "Mallcoo").Build();
            ITrigger returnStockJobTrigger = new CronTriggerImpl("ReturnStockJobTrigger", "Mallcoo", "ReturnStockJob", "Mallcoo", "0 0 * * * ? *");
            sched.ScheduleJob(returnStockJob, returnStockJobTrigger);

            // 库存提醒调度服务
            IJobDetail reminderStockJob = JobBuilder.Create<ReminderStockJob>().WithIdentity("ReminderStockJob", "Mallcoo").Build();
            ITrigger reminderStockJobTrigger = new CronTriggerImpl("ReminderStockJobTrigger", "Mallcoo", "ReminderStockJob", "Mallcoo", "0 0 * * * ? *");
            sched.ScheduleJob(reminderStockJob, reminderStockJobTrigger);

            // 礼品兑礼增减积分超时,退积分服务
            IJobDetail exchangeTimeoutJob = JobBuilder.Create<ExchangeTimeoutJob>().WithIdentity("ExchangeTimeoutJob", "Mallcoo").Build();
            ITrigger exchangeTimeoutJobTrigger = new CronTriggerImpl("ExchangeTimeoutJobTrigger", "Mallcoo", "ExchangeTimeoutJob", "Mallcoo", "0 0/5 * * * ?");
            sched.ScheduleJob(exchangeTimeoutJob, exchangeTimeoutJobTrigger);

            // 补发券
            IJobDetail reissuedCouponJob = JobBuilder.Create<ReissuedCouponJob>().WithIdentity("ReissuedCouponJob", "Mallcoo").Build();
            ITrigger reissuedCouponJobTrigger = new CronTriggerImpl("ReissuedCouponJobTrigger", "Mallcoo", "ReissuedCouponJob", "Mallcoo", "0 0/5 * * * ?");
            sched.ScheduleJob(reissuedCouponJob, reissuedCouponJobTrigger);

            IJobDetail giftOrderExpiredJob = JobBuilder.Create<GiftOrderExpiredJob>().WithIdentity("GiftOrderExpiredJob", "Mallcoo").Build();
            ITrigger giftOrderExpiredJobTrigger = new CronTriggerImpl("GiftOrderExpiredJobTrigger", "Mallcoo", "GiftOrderExpiredJob", "Mallcoo", "0 0/3 * * * ?");
            sched.ScheduleJob(giftOrderExpiredJob, giftOrderExpiredJobTrigger);

            IJobDetail limitStockCountJob = JobBuilder.Create<LimitStockCountJob>().WithIdentity("LimitStockCountJob", "Mallcoo").Build();
            ITrigger limitStockCountJobTrigger = new CronTriggerImpl("LimitStockCountJobTrigger", "Mallcoo", "LimitStockCountJob", "Mallcoo", "0 0 0 * * ? *");
            sched.ScheduleJob(limitStockCountJob, limitStockCountJobTrigger);

        }

        protected override void OnStop()
        {
            sched.Shutdown();
            log.Error("礼品服务关闭");
        }

        private static NameValueCollection GetProperties()
        {
            var properties = new NameValueCollection();
            properties["quartz.scheduler.instanceName"] = "RemoteServerSchedulerClient";

            // set thread pool info
            properties["quartz.threadPool.type"] = "Quartz.Simpl.SimpleThreadPool, Quartz";
            properties["quartz.threadPool.threadCount"] = "5";
            properties["quartz.threadPool.threadPriority"] = "Normal";

            // set remoting expoter
            properties["quartz.scheduler.exporter.type"] = "Quartz.Simpl.RemotingSchedulerExporter, Quartz";
            //properties["quartz.scheduler.exporter.port"] = "6881";
            properties["quartz.scheduler.exporter.bindName"] = "QuartzScheduler";
            properties["quartz.scheduler.exporter.channelType"] = "tcp";
            properties["quartz.scheduler.exporter.channelName"] = "httpQuartz";
            return properties;
        }
    }
}
