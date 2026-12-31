using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService.OrderCoupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 西瓜券相关
    /// </summary>
    [RoutePrefix("XiGua")]
    public class XiGuaCouponController : BaseController
    {

        /// <summary>
        /// 发券通知任务
        /// </summary>
        /// <returns></returns>
        [Route("SendCoupon/Notify")]
        [HttpPost]
        public async Task<JobResponse<string>> SendCouponNotify() {
            return await XiGuaCouponTaskService.GetInstance.Job(1);
        } 
        
        ///// <summary>
        ///// 券作废任务
        ///// </summary>
        ///// <returns></returns>
        //[Route("Coupon/Cancel")]
        //[HttpPost]
        //public async Task<JobResponse<string>> CouponCancel() {
        //    return await XiGuaCouponTaskService.GetInstance.Job(2);
        //}

        /// <summary>
        /// 券核销任务
        /// </summary>
        /// <param name="type">type 3 核销 4 撤销核销</param>
        /// <returns></returns>
        [Route("Coupon/Verifty")]
        [HttpPost]
        public async Task<JobResponse<string>> CouponVerifty(int type)
        {
            return await XiGuaCouponTaskService.GetInstance.Verifty(type);
        }

        /// <summary>
        /// 团券通知
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        [Route("Group/Notify")]
        [HttpPost]
        public async Task<JobResponse<string>> GroupCouponNotify(int type) {
            return await XiGuaCouponTaskService.GetInstance.GroupCouponNotify(type);
        }
    }
}
