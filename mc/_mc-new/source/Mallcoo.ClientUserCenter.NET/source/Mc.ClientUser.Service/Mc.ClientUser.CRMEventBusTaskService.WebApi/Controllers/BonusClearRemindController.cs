using Mc.ClientUser.EBService;
using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.TaskService.WebApi.Controllers
{
    /// <summary>
    /// 积分清零
    /// </summary>
    [ApiController]
    [Route("[controller]/[action]")]
    public class BonusClearRemindController : ControllerBase
    {
        private readonly TSPCRMBonusClearRemindTaskService _crmBonusClearRemindTaskService;
        public BonusClearRemindController()
        {
            _crmBonusClearRemindTaskService = new TSPCRMBonusClearRemindTaskService();
        }

        [HttpPost]
        public async Task<JobResponse<string>> Dequeue(JobRequest<long> request)
        {
            if (request == null || request.Data <= 0)
            {
                return JobResponse.Bad("请求参数失败");
            }
            var result = await _crmBonusClearRemindTaskService.DequeueAsync(request.Data);
            return JobResponse<string>.Create("", result.Code, result.Message);
        }
    }
}
