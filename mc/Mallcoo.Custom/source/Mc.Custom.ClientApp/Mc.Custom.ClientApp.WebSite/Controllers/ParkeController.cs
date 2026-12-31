using Mallcoo.Extensions.Mvc.Filters;
using Mc.Custom.ClientApp.WebSite.Filters;
using Mc.Mobile.WebSite.Util;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class ParkeController : BaseController
    {
        #region 无牌车 旧版
        /// <summary>
        /// 入场
        /// </summary>
        /// <returns></returns>
        //[Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID(isNotLoginForAli: true)]
        [AutoGetOpenId(isHardValidOpenIdForAlipay: false)]
        public ActionResult Enter()
        {
            ViewBag.OpenID = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            return View();
        }

        [AutoGetOpenId(isHardValidOpenIdForAlipay: false)]
        public ActionResult AEnter()
        {
            ViewBag.OpenID = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            return View();
        }

        [AutoGetOpenId(isHardValidOpenIdForAlipay: false)]
        public ActionResult AExit()
        {
            ViewBag.OpenID = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            return View();
        }

        /// <summary>
        /// 顺德华侨城入场
        /// </summary>
        /// <returns></returns>
        //[Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID(isNotLoginForAli: true)]
        [AutoGetOpenId(isHardValidOpenIdForAlipay: false)]
        public ActionResult SdEnter()
        {
            ViewBag.OpenID = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            return View();
        }


        /// <summary>
        /// 入场登录结果页
        /// </summary>
        /// <returns></returns>
        //[Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]
        [AutoGetOpenId(isHardValidOpenIdForAlipay: false)]
        public ActionResult NoCarResult()
        {
            ViewBag.OpenID = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            return View();
        }

        /// <summary>
        /// 出场
        /// </summary>
        /// <returns></returns>
        //[Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID(isNotLoginForAli: true)]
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

        /// <summary>
        /// 获取车牌
        /// </summary>
        /// <returns></returns>
        //[Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]
        [AutoGetOpenId(isHardValidOpenIdForAlipay: false)]
        public ActionResult CarNo()
        {
            ViewBag.OpenID = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            return View();
        }

        /// <summary>
        /// 宜家车场
        /// </summary>
        /// <returns></returns>
        //[Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        [AutoGetOpenId(isHardValidOpenIdForAlipay: false)]
        public ActionResult IKEAParking()
        {
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        //[Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]
        [AutoGetOpenId(isHardValidOpenIdForAlipay: false)]
        public ActionResult LNParking()
        {
            return View();
        }
        #endregion

        #region 无牌车 新版
        /// <summary>
        /// 入场
        /// </summary>
        /// <returns></returns>
        //[Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID(isNotLoginForAli: true)]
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
        //[Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID(isNotLoginForAli: true)]
        [AutoGetOpenId(isHardValidOpenIdForAlipay: false)]
        public ActionResult Out()
        {
            ViewBag.OpenID = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            return View();
        }
        #endregion

        #region 有牌车快捷出场
        /// <summary>
        /// 快捷出场(有牌车无需openid)
        /// </summary>
        /// <returns></returns>
        public ActionResult QExit()
        {
            return View();
        }
        #endregion
    }
}