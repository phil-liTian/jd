using Mc.ClientUser.Service.TaskService;
using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.TaskService.WebApi.Controllers
{
    /// <summary>
    /// 支付宝积分清零消息发送任务
    /// </summary>
    [ApiController]
    [Route("[controller]/[action]")]
    public class AliPayBonusClearSendMeassgeTaskController : ControllerBase
    {
        private readonly AliPayBonusClearSendMeassgeTaskService _service;

        public AliPayBonusClearSendMeassgeTaskController()
        {
            _service = new AliPayBonusClearSendMeassgeTaskService();
        }

        /// <summary>
        /// 执行支付宝积分清零消息发送
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JobResponse<string>> Execute(int limit = 1000)
        {
            var result = await _service.ExecuteAsync(limit);
            return JobResponse<string>.Create("", result.Code, result.Message);
        }
    }
}
