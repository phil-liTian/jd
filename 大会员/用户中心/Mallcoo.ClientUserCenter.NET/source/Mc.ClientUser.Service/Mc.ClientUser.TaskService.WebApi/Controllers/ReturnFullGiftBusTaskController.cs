using Mc.ClientUser.EBService;
using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.TaskService.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class ReturnFullGiftBusTaskController : ControllerBase
    {
        private readonly TSPReturnFullGiftBusTaskService _returnFullGiftBusTaskService;
        public ReturnFullGiftBusTaskController()
        {
            _returnFullGiftBusTaskService = new TSPReturnFullGiftBusTaskService();
        }

        [HttpPost]
        public async Task<JobResponse<string>> Enqueue(int limit = 10)
        {
            var result = await _returnFullGiftBusTaskService.EnqueueAsync(limit);
            return JobResponse<string>.Create("", result.Code, result.Message);
        }

        [HttpPost]
        public async Task<JobResponse<string>> Dequeue(JobRequest<long> request)
        {
            if (request == null || request.Data <= 0)
            {
                return JobResponse.Bad("请求参数失败");
            }
            var result = await _returnFullGiftBusTaskService.DequeueAsync(request.Data);
            return JobResponse<string>.Create("", result.Code, result.Message);
        }
    }
}
