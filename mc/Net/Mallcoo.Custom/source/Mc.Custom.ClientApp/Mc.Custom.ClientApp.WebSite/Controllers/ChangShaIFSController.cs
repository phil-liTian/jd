using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 【10248】【长沙IFS】会员手册页面定制
    /// </summary>
    public class ChangShaIFSController : BaseController
    {
        // GET: ChangShaIFS
        [HttpGet]
        //加入我们
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult JoinUs()
        {
            return View();
        }

        [HttpGet]
        //会员礼遇
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult MembersBenefits()
        {
            return View();
        }
    }
}