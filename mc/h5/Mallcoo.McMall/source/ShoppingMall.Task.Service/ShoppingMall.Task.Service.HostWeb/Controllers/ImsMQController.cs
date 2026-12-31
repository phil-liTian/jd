using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService.ImsMessage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// IMS消息推送
    /// </summary>
    [RoutePrefix("ImsMQ")]
    public class ImsMQController : ApiController
    {
        /// <summary>
        /// 消息推送
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Publish")]
        [RedisLock(expireTime: 60)]
        public JobResponse Publish()
        {
            var result = new JobResponse();
            try
            {
                IMSMessageTaskService.PublishMessage();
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