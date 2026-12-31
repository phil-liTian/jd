using Mc.Gift.Repository;
using Mc.MessageCenter.Client.Std;
using NLog;

namespace Mc.Gift.Service.API.Job
{
    /// <summary>
    /// 库存提醒调度
    /// </summary>
    public class ReminderStockJob
    {
        private Logger _log;

        private MallGiftConfigRepo _mallGiftConfigRepo;

        private GiftInfoRepo _giftInfoRepo;
        private TemplateMessageService _templateMessageService;


        public ReminderStockJob(MallGiftConfigRepo mallGiftConfigRepo, GiftInfoRepo giftInfoRepo, TemplateMessageService templateMessageService)
        {
            this._log = Mallcoo.Extensions.NLogFactory.Instance;
            this._mallGiftConfigRepo = mallGiftConfigRepo;
            this._giftInfoRepo = giftInfoRepo;
            this._templateMessageService = templateMessageService;
        }
        /// <summary>
        /// 执行任务
        /// </summary>
        /// <param name="context"></param>
        public async Task Execute()
        {
            // 开启库存提醒的商场
            var mallConfigList = await _mallGiftConfigRepo.GetListAsync(e => e.IsOpenStockReminder);
            if (mallConfigList != null && mallConfigList.Count > 0)
            {
                foreach (var config in mallConfigList)
                {
                    // 当前时间
                    var nowHour = DateTime.Now.Hour;
                    if (config.StockReminder != null && config.StockReminder.StartHour <= nowHour && config.StockReminder.EndHour >= nowHour)
                    {
                        // 礼品库存低于
                        var giftCount = await _giftInfoRepo.CountAsync(e => e.MallID == config.MallID && e.Status == Mc.Gift.Enum.GiftStatus.Normal && e.ExchangeStartTime <= DateTime.Now && DateTime.Now <= e.ExchangeEndTime && e.StockCount <= config.StockReminder.Count);
                        if (giftCount > 0)
                        {
                            var mobiles = config.StockReminder.MobileList.Split(',');
                            foreach (var mobile in mobiles)
                            {
                                try
                                {
                                    var response = await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(new MessageCenter2.Client.Std.contract.SendMessageRequest()
                                    {
                                        MallId = config.MallID,
                                        Module = "gift_bonus",
                                        Event = "reminder",
                                        UserAuth = new MessageCenter2.Client.Std.contract.UserAuth()
                                        {
                                            Mobile = mobile
                                        },
                                        Parameters = new Dictionary<string, string>
                                    {
                                                { "MallID", config.MallID.ToString() },
                                                { "MallName", config.MallName },
                                                { "Count", giftCount.ToString() },
                                                { "ReminderCount", config.StockReminder.Count.ToString() }
                                    }
                                    });
                                    _log.Info($"消息中心2.0：{config.MallName}【{config.MallID}】短信提醒【{mobile}】：" + response.Code + "--" + response.Message);
                                }
                                catch (Exception ex)
                                {
                                    _log.Error($"消息中心2.0：{config.MallName}【{config.MallID}】短信提醒【{mobile}】：" +ex.Message);
                                }
                                try
                                {
                                    var response = _templateMessageService.Send(new Mc.MessageCenter.Protocol.Std.TemplateMessage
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
                                    _log.Info($"消息中心1.0：{config.MallName}【{config.MallID}】短信提醒【{mobile}】：" + response.Code + "--" + response.Message);
                                }
                                catch (Exception ex)
                                {

                                    _log.Error($"消息中心1.0：{config.MallName}【{config.MallID}】短信提醒【{mobile}】：" + ex.Message);
                                }
                                    
                                }
                        }
                    }
                }
            }
        }
    }
}
