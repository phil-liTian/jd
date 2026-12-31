using Mc.ClientUser.EBService;
using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.TaskService.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class EventBusTaskController : ControllerBase
    {
        private readonly TSPEventBusTaskService _eventBusTaskService;
        public EventBusTaskController()
        {
            _eventBusTaskService = new TSPEventBusTaskService();
        }

        [HttpPost]
        public async Task<JobResponse<string>> Enqueue(int limit = 200)
        {
            var result = await _eventBusTaskService.EnqueueAsync(limit);
            return JobResponse<string>.Create("", result.Code, result.Message);
        }

        [HttpPost]
        public async Task<JobResponse<string>> Dequeue(JobRequest<long> request)
        {
            if (request == null || request.Data <= 0)
            {
                return JobResponse.Bad("请求参数失败");
            }
            var result = await _eventBusTaskService.DequeueAsync(request.Data);
            return JobResponse<string>.Create("", result.Code, result.Message);
        }
        
        /// <summary>
        /// 将三月前的失败任务归档到失败历史记录表
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JobResponse<string>> FailedArchiving(int limit = 1000)
        {
            var result = await _eventBusTaskService.ArchivingAsync(limit);
            return JobResponse.Create(string.Empty, result.Code, result.Message);
        }
    }
}
