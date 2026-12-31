using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 商场消息推送
    /// </summary>
    [RoutePrefix("MP")]
    public class MPMessageController : ApiController
    {

        /// <summary>
        /// 商场消息推送
        /// </summary>
        /// <returns></returns>
        public JobResponse SendMsg() {
            var result = new JobResponse();
            MPMessgaeTaskService.GetInstance.SendMPMessage();
            //todo
            return result;
        }

        /// <summary>
        /// 商户端短信推送
        /// </summary>
        /// <returns></returns>
        [Route("Shop/Msg")]
        [HttpPost]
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
