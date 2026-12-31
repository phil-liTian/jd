using Mc.PayCenter.Data.DorisRepositorys;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.OffLineModels;
using Mc.PayCenter.Enum;
using Mc.PayCenter.ITaskService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.SDK;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.TaskService
{
    [DependencyIoc(typeof(IMonitorService))]
    public class MonitorService : IMonitorService
    {

        readonly IOffLineConsumeOrderRepository offLineConsumeOrderRepository;
        readonly IOffLineConsumeOrderDorisRepository offLineConsumeOrderDorisRepository;
        readonly IAppNotifyTaskRepository appNotifyTaskRepository;
        readonly Log _log;

        /// <summary>
        /// 最大延迟秒数
        /// </summary>
        private const int MAX_DELAY_SECOND = 60 * 5;
        private const int THRESHOLD = 2000;

        readonly string AlarmUrl = GlobalConfigContainerUtil.Instance().AlarmService;
        readonly string AlarmId = GlobalConfigContainerUtil.Instance().AlarmID;

        public MonitorService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _log = new Log(nameof(MonitorService));
            offLineConsumeOrderRepository = ObjectFactory.GetInstance<IOffLineConsumeOrderRepository>(_services);
            offLineConsumeOrderDorisRepository = ObjectFactory.GetInstance<IOffLineConsumeOrderDorisRepository>(_services);
            appNotifyTaskRepository = ObjectFactory.GetInstance<IAppNotifyTaskRepository>(_services);
        }

        /// <summary>
        /// 消费积分数据同步延迟监控告警
        /// </summary>
        /// <returns></returns>
        public async Task<PayResponse<string>> MonitorAlarm()
        {
            OffLineConsumeOrder mongoOrder = await offLineConsumeOrderRepository.GetLastUpdateOrder();
            if (mongoOrder == null)
            {
                return PayResponse<string>.Error((int)ResponseCode.Error, $"未获取到mongodb中的最新一条券数据");
            }

            OffLineConsumeOrder dorisOrder = await offLineConsumeOrderDorisRepository.GetLastUpdateOrder();
            if (dorisOrder == null)
            {
                return PayResponse<string>.Error((int)ResponseCode.Error, $"未获取到doris中的最新一条券数据");
            }

            //判断间隔时间
            TimeSpan interval = mongoOrder.UpdateTime - dorisOrder.UpdateTime;
            if (interval.TotalSeconds < 0)
            {
                // 可能是时钟不同步
                long secondsDiff = (long)Math.Ceiling(interval.TotalSeconds);
                return PayResponse<string>.Success($"Doris 数据更新时间超前 MongoDB：{secondsDiff}秒");
            }

            string intervalStr = interval.ToString(@"d\.hh\:mm\:ss");
            //如果达到设定的最大延迟，则需要发送告警
            if (interval.TotalSeconds >= MAX_DELAY_SECOND)
            {
                try
                {
                    //发送告警
                    SendRequest sendRequest = new SendRequest()
                    {
                        alarmId = AlarmId,
                        level = 4,
                        title = "支付中心 业务监控-告警",
                        body = $"Mongo2Doris 延时告警：\n OffLineConsumeOrder同步延时：{intervalStr}",
                        emails = new List<string>(),
                        erps = new List<string>()
                    };
                    var sendResult = await CallAlarmSend<ChannelPayResponse<string>>(AlarmUrl, sendRequest);
                    if (sendResult.Code != 1)
                    {
                        return PayResponse<string>.Error((int)ResponseCode.Error, $"发送告警失败，当前延迟：{intervalStr}，失败msg：{sendResult.Message}");
                    }
                }
                catch (Exception ex)
                {
                    _log.Error(ex);
                    return PayResponse<string>.Error((int)ResponseCode.Error, ex.Message);
                }
            }
            return PayResponse<string>.Success($"检查结束，当前延迟：" + intervalStr);
        }

        /// <summary>
        /// 调用发告警接口
        /// </summary>
        /// <param name="alarmUrl"></param>
        /// <param name="alarmId"></param>
        /// <param name="intervalStr"></param>
        /// <returns></returns>
        private static async Task<TResponse> CallAlarmSend<TResponse>(string alarmUrl, SendRequest sendRequest) where TResponse : class
        {
            string url = alarmUrl + "send";
            var response = await HttpUtil.PostAsync(Newtonsoft.Json.JsonConvert.SerializeObject(sendRequest), url, "application/json");
            if (string.IsNullOrWhiteSpace(response))
            {
                var errorMsg = "告警服务无响应或返回空内容";
                throw new InvalidOperationException(errorMsg);
            }
            var sendResult = Newtonsoft.Json.JsonConvert.DeserializeObject<TResponse>(response);
            if (sendResult == null)
            {
                throw new InvalidOperationException("反序列化结果为空");
            }
            return sendResult;
        }

        /// <summary>
        /// 业务测AppNotifyTaskModel积压监控告警
        /// </summary>
        /// <returns></returns>
        public async Task<PayResponse<string>> AppNotifyAlarm() 
        {
            //获取正常状态的任务，OutOfRetryCount超过重试次数的不再处理
            var count = await appNotifyTaskRepository.CountAsync(X => X.NextNotifyTime >= DateTime.Now &&( X.State == NotifyState.Watting || X.State == NotifyState.OutOfRetryCount) && X.Locked == false);
            //如果达到设定的告警阈值，则需要发送告警
            if (count >= THRESHOLD)
            {
                try
                {
                    //发送告警
                    SendRequest sendRequest = new SendRequest()
                    {
                        alarmId = AlarmId,
                        level = 4,
                        title = "支付中心 业务监控-告警",
                        body = $"告警表：AppNotifyTaskModel \n 告警内容:表数量超过{THRESHOLD}, 当前数量为{count} \n 当前时间:{DateTime.Now:yyyy-MM-dd HH:mm:ss}",
                        emails = new List<string>(),
                        erps = new List<string>()
                    };
                    var sendResult = await CallAlarmSend<ChannelPayResponse<string>>(AlarmUrl, sendRequest);
                    if (sendResult.Code != 1)
                    {
                        return PayResponse<string>.Error((int)ResponseCode.Error, $"发送告警失败，当前数量：{count}，失败msg：{sendResult.Message}");
                    }
                }
                catch (Exception ex)
                {
                    _log.Error(ex);
                    return PayResponse<string>.Error((int)ResponseCode.Error, ex.Message);
                }
            }
            return PayResponse<string>.Success($"检查结束，当前数量：" + count);
        }
    }
}
