using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService;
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
    /// 退款相关
    /// </summary>
    [Route("OrderReturn")]
    public class OrderReturnController : BaseController
    {

        /// <summary>
        ///用户申请退款后 自动审核与自动确认打款 任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("AutoReturn/Job")]
        [RedisLock(expireTime: 60)]
        public JobResponse AutoReturn()
        {
            var result = new JobResponse();
            try
            {
                OrderRefundTaskService.GetInstance.AutoReturn();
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
