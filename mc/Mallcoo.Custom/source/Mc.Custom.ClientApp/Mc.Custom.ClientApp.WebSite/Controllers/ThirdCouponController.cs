using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 第三方券
    /// </summary>
    public class ThirdCouponController : BaseController
    {
        #region 第三方券操作
        /// <summary>
        /// 第三方券列表
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> CouponList()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }

        /// <summary>
        /// 第三方券详情
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult CouponDetail()
        {
            return View();
        }
        #endregion
    }
}