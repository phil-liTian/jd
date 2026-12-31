using Mc.ClientUser.EBService;
using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.TaskService.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class MpExportBusTaskController : ControllerBase
    {
        private readonly TSPMpExportBusTaskService _mpExportBusTaskService;
        public MpExportBusTaskController()
        {
            _mpExportBusTaskService = new TSPMpExportBusTaskService();
        }

        [HttpPost]
        public async Task<JobResponse<string>> Enqueue(int limit = 10)
        {
            var result = await _mpExportBusTaskService.EnqueueAsync(limit);
            return JobResponse<string>.Create("", result.Code, result.Message);
        }

        [HttpPost]
        public async Task<JobResponse<string>> Dequeue(JobRequest<long> request)
        {
            if (request == null || request.Data <= 0)
            {
                return JobResponse.Bad("请求参数失败");
            }
            var result = await _mpExportBusTaskService.DequeueAsync(request.Data);
            return JobResponse<string>.Create("", result.Code, result.Message);
        }
    }
}
