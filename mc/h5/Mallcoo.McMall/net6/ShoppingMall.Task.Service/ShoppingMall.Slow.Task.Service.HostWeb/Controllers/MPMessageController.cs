using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService;

namespace ShoppingMall.Slow.Task.Service.HostWeb.Controllers
{
    [Route("MP")]
    public class MPMessageController : BaseController
    {
        /// <summary>
        /// 商场消息推送
        /// </summary>
        /// <returns></returns>
        [HttpPost("SendMsg")]
        public JobResponse<string> SendMsg()
        {
            try
            {
                MPMessgaeTaskService.GetInstance.SendMPMessage();
            }
            catch (Exception ex)
            {

                return JobResponse.Bad(ex.Message);
            }
            return JobResponse.Ok("执行成功");
        }
    }
}
