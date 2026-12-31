using Mc.ClientUser.Service.TaskService.CRMSyncTask;
using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.TaskService.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class MallCardSNSController : ControllerBase
    {
        private readonly CRMSyncService _crmSyncService;
        public MallCardSNSController()
        {
            var appID = System.Configuration.ConfigurationManager.AppSettings["TSP.AppID.MallCardSNS"];
            _crmSyncService = new CRMSyncService(appID);
        }

        [HttpPost]
        public async Task<JobResponse<string>> Enqueue(int limit = 200)
        {
            var result = await _crmSyncService.EnqueueAsync(limit);
            return JobResponse<string>.Create(string.Empty, result.Code, result.Message);
        }
        
        /// <summary>
        /// 将三月前的失败任务归档到失败历史记录表
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JobResponse<string>> FailedArchiving(int limit = 1000)
        {
            var result = await _crmSyncService.ArchivingAsync(limit);
            return JobResponse.Create(string.Empty, result.Code, result.Message);
        }
    }
}
