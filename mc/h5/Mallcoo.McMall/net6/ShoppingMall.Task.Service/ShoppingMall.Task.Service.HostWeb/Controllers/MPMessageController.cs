using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService;
using ShoppingMall.Task.Service.HostWeb.Filter;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 商场消息推送
    /// </summary>
    [Route("MP")]
    public class MPMessageController : ControllerBase
    {

        ///// <summary>
        ///// 商场消息推送
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost("SendMsg")]
        //public JobResponse<string> SendMsg() {
        //    try
        //    {
        //        MPMessgaeTaskService.GetInstance.SendMPMessage();
        //    }
        //    catch (Exception ex)
        //    {

        //        return JobResponse.Bad(ex.Message);
        //    }
        //    return JobResponse.Ok("执行成功");
        //}

        /// <summary>
        /// 商户端短信推送
        /// </summary>
        /// <returns></returns>
        [HttpPost("Shop/Msg")]
        [RedisLock(expireTime: 60)]
        public JobResponse ShopMsg() {
            var result = new JobResponse();
            try
            {
                MessageRemindSendService.SendMessageJob();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }
    }
}
