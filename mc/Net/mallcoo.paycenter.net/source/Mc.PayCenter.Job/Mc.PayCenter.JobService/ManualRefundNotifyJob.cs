using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.ContactConfig;
using Mc.PayCenter.Util;
using Quartz;

namespace Mc.PayCenter.JobService
{
    [DisallowConcurrentExecution]
    public class ManualRefundNotifyJob : DistributeJob
    {
        readonly IManualRefundTaskRepository _taskRepository;
        readonly IContactRepository _contactRepository;
        readonly ICurrentNotifyConfigRepository _currentNotifyConfig;
        readonly INotifyConfigRepository _notifyConfig;
        readonly Log _log;
        static bool _isExctuing=false;


        public ManualRefundNotifyJob()
        {
            var _services = GlobalAppContext.ServicesCollection;
            _taskRepository = ObjectFactory.GetInstance<IManualRefundTaskRepository>(_services);
            _contactRepository = ObjectFactory.GetInstance<IContactRepository>(_services);
            _currentNotifyConfig = ObjectFactory.GetInstance<ICurrentNotifyConfigRepository>(_services);
            _notifyConfig = ObjectFactory.GetInstance<INotifyConfigRepository>(_services);
            _log = new Log(nameof(ManualRefundNotifyJob));
        }

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_isExctuing)
                return;
            _isExctuing = true;
            try
            {
                //取出任务
                var tasks = await _taskRepository.GetNotifyTask();
                //如果无任务直接返回
                if (tasks == null || tasks.Count == 0)
                    return;
                //商场ID列表
                var mallIds = tasks.Select(a => a.MallId).Distinct().ToList();
                //通知配置
                var configList = await _notifyConfig.GetConfigByMallIds(mallIds);
                if (configList == null || configList.Count == 0)
                    return;
                var cids = configList.Select(a => a.ContactId).Distinct().ToList();
                //联系人
                var contacts = await _contactRepository.GetContactsById(cids);
                if (contacts == null || contacts.Count == 0)
                    return;
                var list = tasks.GroupBy(a => a.MallId).Select(g => new
                {
                    MallId = g.Key,
                    Count = g.Count(),
                    Amount = g.Sum(a => a.RefundAmount),
                    TaskIds = g.Select(a => a.ID).ToList(),
                }).ToList();
                var configIds = configList.Select(a => a.ID).ToList();
                //通知记录
                var currentConfigs = await _currentNotifyConfig.GetCurrentConfigByIds(configIds);
                var env = GetEnv();
                foreach (var group in list)
                {
                    var url = $"http://pay.mp{env}.mallcoo.cn/ManualRefund/List?MallId={group.MallId}&groupid=3";
                    var msg = $"您有{group.Count}条需要处理的退款，总金额{group.Amount}元，处理地址：{url}";
                    var mallConfigs = configList.Where(a => a.MallId == group.MallId).ToList();
                    if (mallConfigs.Count == 0)
                    {
                        await _taskRepository.FailedTasks(group.TaskIds, "未找到联系人发送配置");
                    }
                    var sendCount = 0;
                    foreach (var config in mallConfigs)
                    {
                        if (!ValidateNotifyTime(config.NotifyHour))
                            continue;
                        var currentConfig = currentConfigs.FirstOrDefault(a => a.ID == config.ID) ??
                                            await InserCurrentConfig(config);
                        // 验证当天记录是否达到发送次数
                        if (!ValidateConfig(currentConfig, config))
                            continue;
                        var contact = contacts.FirstOrDefault(a => a.ID == config.ContactId);
                        //验证联系人
                        if (string.IsNullOrEmpty(contact?.Phone)||!contact.Enabled)
                            continue;
                        SendMsg(msg, contact.Phone, group.MallId);
                        sendCount++;
                        currentConfig.NotifyCount++;
                        currentConfig.NextNotifyTime = GetNextNotifyTime(config.NotifyInterval);
                        currentConfig.LastNotifyDate = DateTime.Now.Date;
                        await _currentNotifyConfig.InsertOrUpdateAsync(currentConfig);

                    }
                    // 如果发送条数大于0，则做成功处理
                    if (sendCount > 0)
                        await _taskRepository.CompletedTasks(group.TaskIds);
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            finally
            {
                _isExctuing = false;
            }

        }

        private bool ValidateNotifyTime(string notifyHour)
        {
            var time = DateTime.Now;
            var timeStr = notifyHour.Split('-');
            if (timeStr.Length != 2)
                return false;
            try
            {
                timeStr[0] = timeStr[0].Trim().Length == 5 ? timeStr[0].Trim() : $"0{timeStr[0].Trim()}";
                timeStr[1] = timeStr[1].Trim().Length == 5 ? timeStr[1].Trim() : $"0{timeStr[1].Trim()}";
                var start = DateTime.ParseExact(timeStr[0], "HH:mm", null);
                var end = DateTime.ParseExact(timeStr[1], "HH:mm", null);
                if (start == end)
                    return true;
                if (time.Hour < start.Hour || time.Hour > end.Hour)
                    return false;
                if (time.Hour == start.Hour && (time.Minute < start.Minute || time.Minute > end.Minute))
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
            return true;
        }

        private bool SendMsg(string msg, string phone, long mallId)
        {
             SmsHelper.Result result = SmsHelper.SmsOutSideHelper.SingleSend(new SmsHelper.Entity.Sms()
            {
                MallID = mallId,
                Message = msg,
                Mobile = phone,
                SmsSendType = SmsHelper.SmsSendType.Content
            });
            return result?.m == 1;
        }

        private async Task<CurrentNotifyConfig> InserCurrentConfig(NotifyConfig config)
        {
            var currentConfig = new CurrentNotifyConfig
            {
                ID = config.ID,
                ContactId = config.ContactId,
                LastNotifyDate = DateTime.Now.Date,
                MallId = config.MallId,
                NextNotifyTime = DateTime.Now,
                NotifyCount = 0,
                NotifyEvent = config.NotifyEvent,
            };
            await _currentNotifyConfig.InsertAsync(currentConfig);
            return currentConfig;
        }

        private DateTime GetNextNotifyTime(string interval)
        {
            var inter = interval.Substring(0, interval.Length - 1);
            var unit = interval.Substring(interval.Length - 1, 1);
            int h;
            if (!int.TryParse(inter, out h))
                h = 15;
            switch (unit)
            {
                case "h":
                    return DateTime.Now.AddHours(h);
                case "m":
                    return DateTime.Now.AddMinutes(h);
                case "s":
                    return DateTime.Now.AddSeconds(h);
            }
            return DateTime.Now.AddSeconds(15);
        }
        /// <summary>
        /// 验证发送配置
        /// </summary>
        /// <param name="curConfig"></param>
        /// <param name="config"></param>
        /// <returns></returns>
        private bool ValidateConfig(CurrentNotifyConfig curConfig, NotifyConfig config)
        {
            if (curConfig.LastNotifyDate < DateTime.Now.Date)
            {
                curConfig.NotifyCount = 0;
                curConfig.LastNotifyDate = DateTime.Now.Date;
                return true;
            }
            //如果次数配置为0则表示不限制
            if (config.TotalCount != 0 && curConfig.NotifyCount >= config.TotalCount)
                return false;
            if (curConfig.NextNotifyTime > DateTime.Now)
            {
                return false;
            }
            return true;
        }

        private string GetEnv()
        {
            var env = GlobalConfigContainerUtil.Instance().Tracing.Environment;
            switch (env)
            {
                case "0":
                case "10":
                    return "-t";
                case "1":
                    return "-p";
            }
            return "";
        }
    }
}

