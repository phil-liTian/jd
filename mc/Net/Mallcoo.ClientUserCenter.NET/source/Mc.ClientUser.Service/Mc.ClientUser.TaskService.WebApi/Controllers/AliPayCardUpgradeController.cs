using Mc.ClientUser.Service.TaskService;
using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.ClientUser.TaskService.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class AliPayCardUpgradeController : ControllerBase
    {
        private readonly AliPayCardUpgradeTspService _service;

        public AliPayCardUpgradeController()
        {
            var appID = ConfigurationManager.AppSettings["TSP.AppID.AliPayCardUpgrade"];
            _service = new AliPayCardUpgradeTspService(appID);
        }

        [HttpPost]
        public async Task<JobResponse<string>> Enqueue(int limit = 100)
        {
            var result = await _service.EnqueueAsync(limit);
            return JobResponse<string>.Create("", result.Code, result.Message);
        }

        [HttpPost]
        public async Task<JobResponse<string>> Maintain(int limit = 100)
        {
            var result = await _service.MaintainAsync(limit);
            return JobResponse<string>.Create("", result.Code, result.Message);
        }

        [HttpPost]
        public async Task<JobResponse<string>> Compensate(int limit = 100)
        {
            var result = await _service.CompensateAsync(limit);
            return JobResponse<string>.Create("", result.Code, result.Message);
        }

        [HttpPost]
        public async Task<JobResponse<string>> Rollback(int limit = 100)
        {
            var result = await new AliPayCardRollbackTspService().RollbackAsync(limit);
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
