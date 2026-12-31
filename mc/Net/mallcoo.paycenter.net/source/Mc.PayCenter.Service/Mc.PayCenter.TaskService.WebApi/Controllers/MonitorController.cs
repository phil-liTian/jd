using Mc.HF.ContractModels;
using Mc.PayCenter.ITaskService;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.TaskService.WebApi.Controllers
{
    /// <summary>
    /// 监控Controller
    /// </summary>
    [Route("[controller]/[action]")]
    public class MonitorController : ApiControllerBase
    {
        readonly IMonitorService monitorService;

        public MonitorController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            monitorService = Mc.PayCenter.Util.ObjectFactory.GetInstance<IMonitorService>(_services);
        }



        #region 消费积分数据同步延迟监控告警任务

        [HttpPost]
        public async Task<JobResponse<string>> OffLineConsumeOrderMonitorAlarm()
        {
            var result = await monitorService.MonitorAlarm();
            return JobResponse<string>.Create(result.Data, result.Code, result.Message);
        }

        #endregion

        #region 业务测AppNotifyTaskModel积压监控告警任务

        [HttpPost]
        public async Task<JobResponse<string>> AppNotifyTaskMonitorAlarm()
        {
            var result = await monitorService.AppNotifyAlarm();
            return JobResponse<string>.Create(result.Data, result.Code, result.Message);
        }

        #endregion
    }
}
