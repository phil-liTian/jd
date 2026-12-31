using Mc.ClientUser.Service.MQSubscribe.ConsumeBonusCheck;
using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.TaskService.WebApi.Controllers
{
    /// <summary>
    /// 消费积分核查补全。TSP 实时任务 RouteUrl=/ConsumeBonusCheck/Dequeue，Data=核查单ID。
    /// </summary>
    [ApiController]
    [Route("[controller]/[action]")]
    public class ConsumeBonusCheckController : ControllerBase
    {
        [HttpPost]
        public async Task<JobResponse<string>> Dequeue(JobRequest<long> request)
        {
            if (request == null || request.Data <= 0)
            {
                return JobResponse.Bad("请求参数失败");
            }
            var result = await ConsumeBonusCheckSub.FillAsync(request.Data);
            return JobResponse<string>.Create("", result.Code, result.Message);
        }
    }
}
