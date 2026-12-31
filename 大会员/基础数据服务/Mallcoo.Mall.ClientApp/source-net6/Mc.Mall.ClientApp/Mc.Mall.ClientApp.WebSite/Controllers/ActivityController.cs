using Mc.ClientUser.Auth.CacheClient;
using Mc.Mall.ClientApp.WebSite.Util;
using Mc.Mobile.WebSite.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 活动
    /// </summary>
    public class ActivityController : BaseController
    {
        /// <summary>
        /// 活动详情
        /// </summary>
        /// <returns></returns>
        public ActionResult Detail()
        {
            return Redirect(WebConfig.SiteDomain_Promotion + Request.GetRawUrl());
            //return View();
        }

        /// <summary>
        /// 活动报名---老的
        /// </summary>
        /// <returns></returns>
        public ActionResult SignUp2()
        {
            return Redirect(WebConfig.SiteDomain_Promotion + Request.GetRawUrl());
            //return View();
        }
        /// <summary>
        /// 活动报名3期
        /// </summary>
        /// <returns></returns>
        public ActionResult SignUp()
        {
            return Redirect(WebConfig.SiteDomain_Promotion + Request.GetRawUrl());
            //return View();
        }

        /// <summary>
        /// 活动报名模板页
        /// </summary>
        /// <returns></returns>
        public ActionResult SignUpTmp()
        {
            return Redirect(WebConfig.SiteDomain_Promotion + Request.GetRawUrl());
            //return View();
        }
         
        /// <summary>
        /// 我的活动
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        public ActionResult MyActivity()
        {
            return Redirect(WebConfig.SiteDomain_Promotion + Request.GetRawUrl());
            //return View();
        }
    }
}