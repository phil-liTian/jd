using Mc.Custom.Service.HostWins.Job;
using Mc.Custom.Service.HostWins.Util;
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

namespace Mc.Custom.Service.HostWins
{
    public partial class MainService : ServiceBase
    {
        List<IScheduler> schedulers = new List<IScheduler>();

        public MainService()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            // 每小时执行一次
            //var schedule = ScheduleHelpler.ExcuteByCron<MotionStatisticsJob>("0 0 0/1 * * ?");
            //schedulers.Add(schedule);
            Mc.Util.LocalLog.GetInstance.LogInfo("Mc.Custom.Service.HostWinS服务启动");
         
            // 每日 1 点  2 点 3点 执行
            //schedulers.Add(ScheduleHelpler.ExcuteByCron<CeAirBonusJob>("0 0 01,02,03 * * ?"));//0 0 01,02,03 * * ?
            // 每分钟执行一次
            // schedulers.Add(ScheduleHelpler.ExcuteByCron<LeaseJob>("0 0/1 * * * ?"));
            // 每分钟执行一次
            schedulers.Add(ScheduleHelpler.ExcuteByCron<DepositJob>("0 0/1 * * * ?"));
            //每30s执行一次
            // schedulers.Add(ScheduleHelpler.ExcuteByCron<ParkingReservationJob>("0/30 * * * * ?"));
            //券记录异步导入 每5分钟执行一次
            //schedulers.Add(ScheduleHelpler.ExcuteByCron<ImportCouponRecordJob>("0 1/2 * * * ?"));

            // 新城集团商户营销券（凌晨1点执行）
            //schedulers.Add(ScheduleHelpler.ExcuteByCron<WYGroupMarketingProductRelatedCouponJob>("0 0 1 * * ?"));
            // 每1分钟刷新一次
            schedulers.Add(ScheduleHelpler.ExcuteByCron<WYGroupRefreshMarketingProductRelatedCouponJob>("0 * * * * ?"));
            #region 计划清除任务
            //// 重新同步每5分钟执行一次
            //schedulers.Add(ScheduleHelpler.ExcuteByCron<LD_RetrySyncJob>("0 0/3 * * * ?"));
            //// 销售数据同步每30分钟执行一次
            //schedulers.Add(ScheduleHelpler.ExcuteByCron<LD_SalesDataSyncJob>("0 0/30 * * * ?"));
            ////每月初执行一次
            //schedulers.Add(ScheduleHelpler.ExcuteByCron<QuotaCouponJob>("0 0 0 1 1/1 ? *"));
            //// itc会员清零任务
            //schedulers.Add(ScheduleHelpler.ExcuteByCron<ItcClearBonusJob>("0 0 0 * * ?"));//0 0 01,02,03 * * ?
            //// 新天地获取商户数据（每30分钟生成一次）
            //schedulers.Add(ScheduleHelpler.ExcuteByCron<XTD_ShopDataJob>("0 0/30 * * * ?"));
            //// 每俩小时执行一次---》修改成每隔半小时执行一次 2019年12月2日
            //schedulers.Add(ScheduleHelpler.ExcuteByCron<XCTradeBonusJob>("0 0/30 * * * ?"));
            //// 货号同步
            //schedulers.Add(ScheduleHelpler.ExcuteByCron<LD_ShopExtSyncJob>("0 0/5 * * * ?"));
            //// 商户同步每30分钟执行一次
            //schedulers.Add(ScheduleHelpler.ExcuteByCron<LD_ShopSyncJob>("0 0/10 * * * ?"));
            ////商户同步每10分钟执行一次
            //schedulers.Add(ScheduleHelpler.ExcuteByCron<MerchantSynchJob>("0 0/10 * * * ? *"));
            ////每日04时执行
            //schedulers.Add(ScheduleHelpler.ExcuteByCron<CardMembershipLevelJob>("0 0 4 /1 * ?"));
            ////每小时执行一次
            //schedulers.Add(ScheduleHelpler.ExcuteByCron<ReminderJob>("0 1 0/1 * * ? "));
            //// 每日 0点执行 IMS会员任务服务
            //schedulers.Add(ScheduleHelpler.ExcuteByCron<MemberQuestJob>("0 0 0 * * ?")); 
            #endregion
        }

        protected override void OnStop()
        {
            Mc.Util.LocalLog.GetInstance.LogInfo("Mc.Custom.Service.HostWinS服务停止");
            foreach (var scheduler in schedulers)
            {
                scheduler.Shutdown();
            }
        }
    }
}