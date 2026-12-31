using Mc.ClientUser.EBService;
using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.TaskService.WebApi.Controllers
{
    /// <summary>
    /// 会员工具
    /// </summary>
    [ApiController]
    [Route("[controller]/[action]")]
    public class MemberToolController : ControllerBase
    {
        private readonly TSPBatchUpLoadEBTaskService _batchUpLoadEBTaskService;
        public MemberToolController()
        {
            _batchUpLoadEBTaskService = new TSPBatchUpLoadEBTaskService();
        }

        [HttpPost]
        public async Task<JobResponse<string>> Generate()
        {
            var result = await _batchUpLoadEBTaskService.GenerateAsync();
            return JobResponse<string>.Create("", result.Code, result.Message);
        }

        [HttpPost]
        public async Task<JobResponse<string>> Enqueue(int limit = 200)
        {
            var result = await _batchUpLoadEBTaskService.EnqueueAsync(limit);
            return JobResponse<string>.Create("", result.Code, result.Message);
        }

        [HttpPost]
        public async Task<JobResponse<string>> Dequeue(JobRequest<long> request)
        {
            if (request == null || request.Data <= 0)
            {
                return JobResponse.Bad("请求参数失败");
            }
            var result = await _batchUpLoadEBTaskService.DequeueAsync(request.Data);
            return JobResponse<string>.Create("", result.Code, result.Message);
        }

        [HttpPost]
        public async Task<JobResponse<string>> Checked()
        {
            var result = await _batchUpLoadEBTaskService.Checked();
            return JobResponse<string>.Create("", result.Code, result.Message);
        }
    }
}
