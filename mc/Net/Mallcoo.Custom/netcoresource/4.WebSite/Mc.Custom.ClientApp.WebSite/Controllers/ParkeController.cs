using Mc.ClientUser.Auth.CacheClient;
using Mc.Custom.ClientApp.WebSite.Util;
using Mc.Mobile.WebSite.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class ParkeController : BaseController
    {
        public ParkeController(UserAuthClient _userAuthClient) : base(_userAuthClient)
        {
        }

        /// <summary>
        /// 入场
        /// </summary>
        /// <returns></returns>
        [AutoGetOpenId(isHardValidOpenIdForAlipay: false)]
        public ActionResult Enter()
        {
            ViewBag.OpenID = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            return View();
        }

        /// <summary>
        /// 出场
        /// </summary>
        /// <returns></returns>
        [AutoGetOpenId(isHardValidOpenIdForAlipay: false)]
        public ActionResult Exit()
        {
            ViewBag.OpenID = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            return View();
        }

        /// <summary>
        /// 直接出场
        /// </summary>
        /// <returns></returns>
        public ActionResult ExitResult()
        {
            return View();
        }

        #region 无牌车 新版
        /// <summary>
        /// 入场
        /// </summary>
        /// <returns></returns>
        [AutoGetOpenId(isHardValidOpenIdForAlipay: false)]
        public ActionResult In()
        {
            ViewBag.OpenID = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            return View();
        }

        /// <summary>
        /// 出场
        /// </summary>
        /// <returns></returns>
        [AutoGetOpenId(isHardValidOpenIdForAlipay: false)]
        public ActionResult Out()
        {
            ViewBag.OpenID = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            return View();
        }
        #endregion
    }
}
