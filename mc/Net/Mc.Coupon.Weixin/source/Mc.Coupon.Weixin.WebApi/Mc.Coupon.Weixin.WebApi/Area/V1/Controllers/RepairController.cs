using Mc.Coupon.Weixin.WebApi.Business.V1;
using Mc.Coupon.Weixin.WebApi.ContractModel;
using Mc.Coupon.Weixin.WebApi.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Coupon.Weixin.WebApi.Area.V1.Controllers
{
    [RoutePrefix("")]
    public class RepairController : BaseController
    {
        private static CouponBusiness business = new CouponBusiness();

        //[HttpPost]
        //[Route("Coupon/Repair/Notify/")]
        //public async Task<APIResponse<string>> RepairNotify()
        //{
        //    return await business.RepairNotify();
        //}

        [HttpPost]
        [Route("Coupon/NotifyTest2Prod")]
        public async Task<APIResponse<string>> NotifyTest2Prod()
        {
            return await business.NotifyTest2Prod();
        }
    }
}
