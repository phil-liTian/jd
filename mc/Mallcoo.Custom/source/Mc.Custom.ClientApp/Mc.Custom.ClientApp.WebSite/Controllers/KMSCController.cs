using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class KMSCController : BaseController
    {
        /// <summary>
        /// 停车场首页
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Park()
        {
            return View();
        }

        /// <summary>
        /// 温馨提示
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Remminder()
        {
            return View();
        }

        /// <summary>
        /// 停车信息
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult ParkDetail()
        {
            return View();
        }

        /// <summary>
        /// 领券成功提示
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult CouponSuccess()
        {
            return View();
        }


        #region 停车权益
        /// <summary>
        /// 停车权益
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult ParkRight() {
            return View();
        }
        #endregion
    }
}