using Mc.ClientUser.EBService;
using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.TaskService.WebApi.Controllers
{
    /// <summary>
    /// 修改手机号
    /// </summary>
    [ApiController]
    [Route("[controller]/[action]")]
    public class ChangeMobileController : ControllerBase
    {
        private readonly TSPChangeMobileBusTaskService _changeMobileBusTaskService;
        public ChangeMobileController()
        {
            _changeMobileBusTaskService = new TSPChangeMobileBusTaskService();
        }

        [HttpPost]
        public async Task<JobResponse<string>> Enqueue(int limit = 200)
        {
            var result = await _changeMobileBusTaskService.EnqueueAsync(limit);
            return JobResponse<string>.Create("", result.Code, result.Message);
        }

        [HttpPost]
        public async Task<JobResponse<string>> Dequeue(JobRequest<long> request)
        {
            if (request == null || request.Data <= 0)
            {
                return JobResponse.Bad("请求参数失败");
            }
            var result = await _changeMobileBusTaskService.DequeueAsync(request.Data);
            return JobResponse<string>.Create("", result.Code, result.Message);
        }
    }
}
