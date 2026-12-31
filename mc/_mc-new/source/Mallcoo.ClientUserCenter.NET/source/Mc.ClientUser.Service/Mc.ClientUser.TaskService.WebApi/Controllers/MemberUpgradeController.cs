using System.Configuration;
using Mc.ClientUser.Service.TaskService;
using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.TaskService.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class MemberUpgradeController : ControllerBase
    {
        private readonly MemberUpgradeService _memberUpgradeService;
        public MemberUpgradeController()
        {
            var appID = System.Configuration.ConfigurationManager.AppSettings["TSP.AppID.SeqMsg"];
            _memberUpgradeService = new MemberUpgradeService(appID);
        }

        [HttpPost]
        public async Task<JobResponse<string>> Enqueue(int limit = 200)
        {
            var result = await _memberUpgradeService.EnqueueAsync(limit);
            return JobResponse<string>.Create("", result.Code, result.Message);
        }
        
        [HttpPost]
        public async Task<JobResponse<string>> Dequeue(JobRequest<long> request)
        {
            if (request == null || request.Data <= 0)
            {
                return JobResponse.Bad("请求参数失败");
            }
            var result = await _memberUpgradeService.DequeueAsync(request.Data);
            return JobResponse<string>.Create("", result.Code, result.Message);
        }

    }
}
