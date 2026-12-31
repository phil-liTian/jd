using Mc.PayCenter.Protocol;

namespace Mc.PayCenter.ITaskService
{
    public interface IMonitorService
    {
        /// <summary>
        /// 消费积分数据同步延迟监控告警
        /// </summary>
        /// <returns></returns>
        Task<PayResponse<string>> MonitorAlarm();

        /// <summary>
        /// 业务测AppNotifyTaskModel积压监控告警
        /// </summary>
        /// <returns></returns>
        Task<PayResponse<string>> AppNotifyAlarm();
    }
}
