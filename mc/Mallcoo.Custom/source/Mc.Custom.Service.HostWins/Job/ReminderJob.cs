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
                            var mobiles = config.ReminderMobiles.Split(',');

                            var request = new Mc.MessageCenter.Protocol.TemplateMessage
                            {
                                MallId = (int)config.MallID,
                                // 业务模块编号
                                BusinessModuleId = "LeaseItem",
                                // 节点编号
                                BusinessNodeId = "LeaseLeaseInventoryReminder",
                                // 参数
                                Parameters = new Dictionary<string, string> {
                                    //{ "MallID", config.MallID.ToString() },
                                    //{ "MallName", config.MallName },
                                    { "ItemName",string.Join("、",items.Select(o=>o.Name))},
                                        //{ "ReminderCount", config.InventoryLowNum.ToString() }
                                    }
                            };
                            foreach (var mobile in mobiles)
                            {
                                request.Mobile = mobile;
                                var response = Mc.MessageCenter.Client.TemplateMessageService.Instance.Send(request);
                                Mc.Util.Loger.GetInstance.LogInfo("短信提醒：" + response.Code + "--" + response.Des);
                            }

                        }
                    }
                }
            }
            Mc.Util.LocalLog.GetInstance.LogInfo("ReminderJob:无商场提醒");
        }
    }
}
