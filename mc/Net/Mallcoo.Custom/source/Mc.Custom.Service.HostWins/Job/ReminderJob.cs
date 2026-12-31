using Mc.Custom.MP.Repository.Lease;
using MongoDB.Repository;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Service.HostWins.Job
{
    /// <summary>
    /// 提醒
    /// </summary>
    //[DisallowConcurrentExecution]
    public class ReminderJob : IJob
    {
        private LeaseConfigRepository leaseConfigRepository => RepositoryContainer.Resolve<LeaseConfigRepository>();
        private LeaseItemInfoRepository leaseItemInfoRepository => RepositoryContainer.Resolve<LeaseItemInfoRepository>();

        public void Execute(IJobExecutionContext context)
        {
            Action ac = async () =>
            {
                try
                {
                    await ExecuteAsync(context);
                }
                catch (Exception ex)
                {
                    Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
                }
            };
            ac.Invoke();
        }
        /// <summary>
        /// 执行任务
        /// </summary>
        /// <param name="context"></param>
        public async Task ExecuteAsync(IJobExecutionContext context)
        {
            Mc.Util.LocalLog.GetInstance.LogInfo("ReminderJob 执行" + DateTime.Now.ToString());
            // 开启库存提醒的商场
            var configs = await leaseConfigRepository.GetListAsync(e => e.IsInventoryReminder == true);
            if (configs != null && configs.Count > 0)
            {
                foreach (var config in configs)
                {
                    Mc.Util.LocalLog.GetInstance.LogInfo("ReminderJob:" + config.MallID);
                    // 当前时间
                    var nowHour = DateTime.Now.Hour;
                    //在配置的时间段开始和结束各处理一次
                    if (config.ReminderBegin == nowHour || config.ReminderEnd == nowHour)
                    {
                        Mc.Util.LocalLog.GetInstance.LogInfo("ReminderJob: hour-" + nowHour);
                        //查询低库存物品
                        var items = await leaseItemInfoRepository.GetListAsync(o => o.IsShow && o.Status == Enum.Lease.LeaseItemStatus.OnShelves && o.Inventory <= config.InventoryLowNum);
                        if (items.Count > 0)
                        {
                            Mc.Util.LocalLog.GetInstance.LogInfo("ReminderJob: 存在低库存物品 " + config.MallID);
                        }
                    }
                }
            }
            Mc.Util.LocalLog.GetInstance.LogInfo("ReminderJob:无商场提醒");
        }
    }
}
