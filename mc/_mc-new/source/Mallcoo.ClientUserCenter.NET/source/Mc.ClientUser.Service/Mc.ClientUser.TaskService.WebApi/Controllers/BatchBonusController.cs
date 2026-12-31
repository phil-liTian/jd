using Mc.ClientUser.Service.TaskService.CRMSyncTask;
using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.TaskService.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class BatchBonusController : ControllerBase
    {
        private readonly BatchBonusService _batchBonusService;
        public BatchBonusController()
        {
            var appID = System.Configuration.ConfigurationManager.AppSettings["TSP.AppID.BatchBonus"];
            _batchBonusService = new BatchBonusService(appID);
        }

        /// <summary>
        /// 推送待执行任务至TSP
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JobResponse<string>> Enqueue(int limit = 200)
        {
            var result = await _batchBonusService.EnqueueAsync(limit);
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
            var result = await _batchBonusService.ArchivingAsync(limit);
            return JobResponse.Create(string.Empty, result.Code, result.Message);
        }
    }
}
