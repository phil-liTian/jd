using Quartz.Impl.Triggers;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Quartz.Impl;
using System.Collections.Specialized;
using Microsoft.Extensions.Logging;

namespace Mallcoo.Park.ParkingSevice
{
    public class ParkingService
    {
        private static readonly ISchedulerFactory schedFact = new StdSchedulerFactory(GetProperties());
        private static IScheduler sched;
        private readonly ILogger<ParkingService> _logger;
        public ParkingService(ILogger<ParkingService> logger)
        {
            _logger = logger;
        }
        static ParkingService()
        {
            sched = schedFact.GetScheduler().GetAwaiter().GetResult();
        }
        public async Task OnStart()
        {

            //预发布不开启任务
            if (ConfigInfo.EnvironmentType == 1)
            {
                return;
            }

           await sched.Start();

            _logger.LogError("标准版猫酷车场服务开启");

            #region 车位处理服务
            //高峰时段 11-14,18-20,每10秒钟刷新一次数据，其他时间每1分钟刷一次
            IJobDetail remainSpacesJob1 = JobBuilder.Create<RemainSpacesJob>().WithIdentity("RemainSpacesJob1", "Mallcoo").Build();
            //10秒更新一次
            ITrigger remainSpacesJobTrigger1 = new CronTriggerImpl("RemainSpacesJobTrigger1", "Mallcoo", "RemainSpacesJob1", "Mallcoo", "0/10 * 11-13,18-19 * * ?");
            await sched.ScheduleJob(remainSpacesJob1, remainSpacesJobTrigger1);

            IJobDetail remainSpacesJob2 = JobBuilder.Create<RemainSpacesJob>().WithIdentity("RemainSpacesJob2", "Mallcoo").Build();
            //1分钟更新一次
            ITrigger remainSpacesJobTrigger2 = new CronTriggerImpl("RemainSpacesJobTrigger2", "Mallcoo", "RemainSpacesJob2", "Mallcoo", "0 0/1 0-10,14-17,20-23 * * ?");
            await sched.ScheduleJob(remainSpacesJob2, remainSpacesJobTrigger2);
            #endregion

            #region 超时订单处理服务
            //高峰时段 11-21,每5秒钟刷新一次数据，其他时间每1分钟刷一次
            IJobDetail refundOrderJob1 = JobBuilder.Create<RefundOrderJob>().WithIdentity("RefundOrderJob1", "Mallcoo").Build();
            //10秒更新一次
            ITrigger refundOrderJobTrigger1 = new CronTriggerImpl("RefundOrderJobTrigger1", "Mallcoo", "RefundOrderJob1", "Mallcoo", "0/5 * 11-21 * * ?");
            await sched.ScheduleJob(refundOrderJob1, refundOrderJobTrigger1);

            IJobDetail refundOrderJob2 = JobBuilder.Create<RefundOrderJob>().WithIdentity("RefundOrderJob2", "Mallcoo").Build();
            //1分钟更新一次
            ITrigger refundOrderJobTrigger2 = new CronTriggerImpl("RefundOrderJobTrigger2", "Mallcoo", "RefundOrderJob2", "Mallcoo", "0 0/1 0-10,22-23 * * ?");
            await sched.ScheduleJob(refundOrderJob2, refundOrderJobTrigger2);
            #endregion



            #region 退款操作处理服务
            //高峰时段 11-14,18-20,每5秒钟刷新一次数据，其他时间每10秒刷一次
            IJobDetail refundOperJob1 = JobBuilder.Create<RefundOperJob>().WithIdentity("RefundOperJob1", "Mallcoo").Build();
            //5秒更新一次
            //ITrigger refundOperJobTrigger1 = new CronTriggerImpl("RefundOperJobTrigger1", "Mallcoo", "RefundOperJob1", "Mallcoo", "0/1 * 11-13,18-19 * * ?");
            ITrigger refundOperJobTrigger1 = new CronTriggerImpl("RefundOperJobTrigger1", "Mallcoo", "RefundOperJob1", "Mallcoo", "0/5 * 11-13,18-19 * * ?");
            await sched.ScheduleJob(refundOperJob1, refundOperJobTrigger1);

            IJobDetail refundOperJob2 = JobBuilder.Create<RefundOperJob>().WithIdentity("RefundOperJob2", "Mallcoo").Build();
            //10秒更新一次
            //ITrigger refundOperJobTrigger2 = new CronTriggerImpl("RefundOperJobTrigger2", "Mallcoo", "RefundOperJob2", "Mallcoo", "0/1 * 0-10,14-17,20-23 * * ?");
            ITrigger refundOperJobTrigger2 = new CronTriggerImpl("RefundOperJobTrigger2", "Mallcoo", "RefundOperJob2", "Mallcoo", "0/10 * 0-10,14-17,20-23 * * ?");
            await sched.ScheduleJob(refundOperJob2, refundOperJobTrigger2);

            //每1秒钟刷新一次数据,用于重试
            IJobDetail refundOperJob3 = JobBuilder.Create<RefundOperJobTry>().WithIdentity("RefundOperJob3", "Mallcoo").Build();
            ITrigger refundOperJobTrigger3 = new CronTriggerImpl("RefundOperJobTrigger3", "Mallcoo", "RefundOperJob3", "Mallcoo", "0/1 * * * * ?");
            await sched.ScheduleJob(refundOperJob3, refundOperJobTrigger3);
            #endregion

            #region 熔断预警短信发送

            //高峰时段 11-14,18-20,每10秒钟刷新一次数据，其他时间每1分钟刷一次
            IJobDetail fuseManageJob1 = JobBuilder.Create<FuseManageJob>().WithIdentity("FuseManageJob1", "Mallcoo").Build();
            //10秒更新一次
            ITrigger fuseManageJobTrigger1 = new CronTriggerImpl("FuseManageJobTrigger1", "Mallcoo", "FuseManageJob1", "Mallcoo", "0/10 * 11-13,18-19 * * ?");
            await sched.ScheduleJob(fuseManageJob1, fuseManageJobTrigger1);

            IJobDetail fuseManageJob2 = JobBuilder.Create<FuseManageJob>().WithIdentity("FuseManageJob2", "Mallcoo").Build();
            //1分钟更新一次
            ITrigger fuseManageJobTrigger2 = new CronTriggerImpl("FuseManageJobTrigger2", "Mallcoo", "FuseManageJob2", "Mallcoo", "0 0/1 0-10,14-17,20-23 * * ?");
            await sched.ScheduleJob(fuseManageJob2, fuseManageJobTrigger2);
            #endregion

            #region 入场数据删除 10008

            //每天执行一次，每天01点执行 0 0 1 1/1 * ?
            IJobDetail enterDelJob = JobBuilder.Create<EnterInfoDelJob>().WithIdentity("enterDelJob", "Mallcoo").Build();
            ITrigger enterDelJobTrigger = new CronTriggerImpl("enterDelJobTrigger", "Mallcoo", "enterDelJob", "Mallcoo", "0 0 1 1/1 * ?");
            await sched.ScheduleJob(enterDelJob, enterDelJobTrigger);

            #endregion

            #region 熔断恢复 创建待恢复记录
            //IJobDetail recoverJob = JobBuilder.Create<RecoverJob>().WithIdentity("recoverJob", "Mallcoo").Build();
            //ITrigger recoverJobTrigger = new CronTriggerImpl("recoverJobTrigger", "Mallcoo", "recoverJob", "Mallcoo", "0/10 * * * * ?");
            //sched.ScheduleJob(recoverJob, recoverJobTrigger);

            //每10秒执行一次
            IJobDetail recoverInterfaceJob = JobBuilder.Create<RecoverInterfaceJob>().WithIdentity("recoverInterfaceJob", "Mallcoo").Build();
            ITrigger recoverInterfaceJobTrigger = new CronTriggerImpl("recoverInterfaceJobTrigger", "Mallcoo", "recoverInterfaceJob", "Mallcoo", "0/10 * * * * ?");
            await sched.ScheduleJob(recoverInterfaceJob, recoverInterfaceJobTrigger);
            #endregion

            #region 熔断恢复 执行恢复
            //每10秒执行一次
            IJobDetail recoverInterfaceOperJob = JobBuilder.Create<RecoverInterfaceOperJob>().WithIdentity("recoverInterfaceOperJob", "Mallcoo").Build();
            ITrigger recoverInterfaceOperJobTrigger = new CronTriggerImpl("recoverInterfaceOperJobTrigger", "Mallcoo", "recoverInterfaceOperJob", "Mallcoo", "0/10 * * * * ?");
            await sched.ScheduleJob(recoverInterfaceOperJob, recoverInterfaceOperJobTrigger);
            #endregion


            #region 订单，支付信息补全服务
            IJobDetail PayInfoFix = JobBuilder.Create<PayInfoFix>().WithIdentity("PayInfoFix", "Mallcoo").Build();
            //30分钟更新一次
            ITrigger trigger_pay = new CronTriggerImpl("trigger_pay", "Mallcoo", "PayInfoFix", "Mallcoo", "0 0/30 * * * ?");
            await sched.ScheduleJob(PayInfoFix, trigger_pay);
            #endregion

            #region UUID与UID绑定事件

            //启动订阅
            MqUUIDBindSubJob.Run();

            #endregion
        }

        public void OnStop()
        {
            sched.Shutdown();
            try
            {
                // 停止UUID与UID绑定事件订阅
                MqUUIDBindSubJob.Stop();
            }
            catch
            {
            }
            _logger.LogError("标准版猫酷车场服务关闭");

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
            properties["quartz.scheduler.exporter.port"] = "6781";
            properties["quartz.scheduler.exporter.bindName"] = "QuartzScheduler";
            properties["quartz.scheduler.exporter.channelType"] = "tcp";
            properties["quartz.scheduler.exporter.channelName"] = "httpQuartz";
            return properties;
        }
    }
}
