using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService.OrderCoupon;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 西瓜券相关
    /// </summary>
    [Route("XiGua")]
    public class XiGuaCouponController : BaseController
    {

        /// <summary>
        /// 发券通知任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("SendCoupon/Notify")]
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
        [HttpPost("Coupon/Verifty")]
        public async Task<JobResponse<string>> CouponVerifty(int type)
        {
            return await XiGuaCouponTaskService.GetInstance.Verifty(type);
        }

        /// <summary>
        /// 团券通知
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        [HttpPost("Group/Notify")]
        public async Task<JobResponse<string>> GroupCouponNotify(int type) {
            return await XiGuaCouponTaskService.GetInstance.GroupCouponNotify(type);
        }
    }
}
