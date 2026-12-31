using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService.OrderCoupon;
using ShoppingMall.Task.Service.HostWeb.Filter;
using System;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 卡券订单相关
    /// </summary>
    [Route("CouponOrder")]
    public class CouponOrderController : BaseController
    {

        /// <summary>
        /// 券订单 资金解冻任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("Task/Thaw")]
        [RedisLock(expireTime: 60)]
        public JobResponse CouponOrderThawTask()
        {
            var result = new JobResponse();
            try
            {
                CouponOrderThawTaskService.GetInstance.Job();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.ToString();
            }
            return result;
        }
    }
}
