using Mc.ClientUser.EBService;
using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.TaskService.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class WxWhiteBoxJoinRewardBusTaskController : ControllerBase
    {
        private readonly TSPWxWhiteBoxJoinRewardBusTaskService _service;

        public WxWhiteBoxJoinRewardBusTaskController()
        {
            _service = new TSPWxWhiteBoxJoinRewardBusTaskService();
        }

        [HttpPost]
        public async Task<JobResponse<string>> Enqueue(int limit = 50)
        {
            var result = await _service.EnqueueAsync(limit);
            return JobResponse<string>.Create("", result.Code, result.Message);
        }

        [HttpPost]
        public async Task<JobResponse<string>> Dequeue(JobRequest<long> request)
        {
            if (request == null || request.Data <= 0)
            {
                return JobResponse.Bad("请求参数失败");
            }
            var result = await _service.DequeueAsync(request.Data);
            return JobResponse<string>.Create("", result.Code, result.Message);
        }
    }
}
