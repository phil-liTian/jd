using Mc.Coupon.Weixin.Task.Service.Coupon;
using Mc.HF.ContractModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace Mc.Coupon.Weixin.Task.HostWeb.Controllers
{
    /// <summary>
    /// 券
    /// </summary>
    [RoutePrefix("Coupon")]
    public class CouponController : BaseApiController
    {
        private static CouponUseDetailService couponUseService => new CouponUseDetailService();

        /// <summary>
        /// 券明细通知清结算中心任务
        /// </summary>
        /// <returns></returns>
        [Route("ExcuteCouponUse")]
        [HttpPost]
        public async System.Threading.Tasks.Task<JobResponse<string>> ExcuteCouponUse()
        {
            await couponUseService.ExcuteCouponUseLock();

            return JobResponse.Ok(null, "触发完成");
        }
    }
}