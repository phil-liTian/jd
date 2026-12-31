using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class MBTController : BaseController
    {
        // GET: MBT
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> CouponList()
        {
            var uid = await GetUID();
            if (uid == 0)
            {
                return RedirectLogin();
            }

            //Service.CouponService couponService = new Service.CouponService();
            //var couponListResult = await couponService.GetMBTCouponList(new Service.ContractModel.MBT.MBTCouponListRequest()
            //{
            //    MallID = MallID,
            //    UID = uid
            //});
            ViewBag.UID = uid;
            return View();
        }
    }
}