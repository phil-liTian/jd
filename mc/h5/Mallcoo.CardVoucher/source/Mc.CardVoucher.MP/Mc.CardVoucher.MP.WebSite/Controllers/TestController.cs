using Mc.CardVoucher.MP.Business;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.MP.WebSite.Controllers
{
    /// <summary>
    /// test controller
    /// </summary>
    public class TestController : Controller
    {
        /// <summary>
        /// invoke
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public string Invoke()
        {
            //string mallRuleNo = CouponBusiness.GetCouponRuleNo(10296, 0, 0, 1);
            //string shopRuleNo = CouponBusiness.GetCouponRuleNo(10296, 0, 1983732, 4);
            //string shopRuleNo2 = CouponBusiness.GetCouponRuleNo(10296, 0, 1983732, 5);
            //string groupRuleNo = CouponBusiness.GetCouponRuleNo(0, 252, 0, 2);

            return "OK";
        }
    }
}