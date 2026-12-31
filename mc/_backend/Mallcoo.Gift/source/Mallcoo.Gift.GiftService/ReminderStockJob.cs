using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Quartz;
using Raven.Rpc.HttpProtocol;
using Mc.MessageCenter.Client;
using Mc.Gift.MP.Repository;
using MongoDB.Repository;

namespace Mallcoo.Gift.GiftService
{
    /// <summary>
    /// 库存提醒调度
    /// </summary>
    [DisallowConcurrentExecution]
    public class ReminderStockJob : IJob
    {
        log4net.ILog log = log4net.LogManager.GetLogger("");

        private MallGiftConfigRepo mallGiftConfigRepo = RepositoryContainer.Resolve<MallGiftConfigRepo>();

        private GiftInfoRepo giftInfoRepo = RepositoryContainer.Resolve<GiftInfoRepo>();

        /// <summary>
        /// 执行任务
        /// </summary>
        /// <param name="context"></param>
        public async void Execute(IJobExecutionContext context)
        {
            // 开启库存提醒的商场
            var mallConfigList = await mallGiftConfigRepo.GetListAsync(e => e.IsOpenStockReminder);
            if (mallConfigList != null && mallConfigList.Count > 0)
            {
                foreach(var config in mallConfigList)
                {
                    // 当前时间
                    var nowHour = DateTime.Now.Hour;
                    if (config.StockReminder != null && config.StockReminder.StartHour <= nowHour && config.StockReminder.EndHour >= nowHour)
                    {
                        // 礼品库存低于
                        var giftCount = await giftInfoRepo.CountAsync(e => e.MallID == config.MallID && e.Status == Mc.Gift.Enum.GiftStatus.Normal && e.ExchangeStartTime <= DateTime.Now && DateTime.Now <= e.ExchangeEndTime && e.StockCount <= config.StockReminder.Count);
                        if (giftCount > 0)
                        {
                            var mobiles = config.StockReminder.MobileList.Split(',');
                            foreach (var mobile in mobiles)
                            {
                                var response = Mc.MessageCenter.Client.TemplateMessageService.Instance.Send(new Mc.MessageCenter.Protocol.TemplateMessage
                                {
                                    MallId = (int)config.MallID,
                                    // 业务模块编号
                                    BusinessModuleId = "Gift_Bonus",
                                    // 节点编号
                                    BusinessNodeId = "reminder",
                                    // 参数
                                    Parameters = new Dictionary<string, string> {
                                        { "MallID", config.MallID.ToString() },
                                        { "MallName", config.MallName },
                                        { "Count", giftCount.ToString() },
                                        { "ReminderCount", config.StockReminder.Count.ToString() }
                                    },
                                    Mobile = mobile,
                                });
                                log.Error("短信提醒：" + response.Code + "--" + response.Des);
                            }
                        }
                    }
                }
            }
        }
    }
}
