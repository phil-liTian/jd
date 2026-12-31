using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService.ImsMessage;
using ShoppingMall.Task.Service.HostWeb.Filter;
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
    [Route("ImsMQ")]
    public class ImsMQController : ControllerBase
    {
        /// <summary>
        /// 消息推送
        /// </summary>
        /// <returns></returns>
        [HttpPost("Publish")]
        [RedisLock(expireTime: 60)]
        public JobResponse Publish(int count = 5)
        {
            var result = new JobResponse();
            try
            {
                IMSMessageTaskService.PublishMessage(count);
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