using Mc.Custom.ClientApp.WebSite.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 欢乐海岸
    /// </summary>
    public class HLHAController : BaseController
    {
        [UserOpenID]
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> OpenUser(string q)
        {
            var uid = await GetUID();
            if (uid > 0)
            {
                //跳转到开卡
                return RedirectToAction("OpenMallCard", new { q });
            }
            return View();
        }
        [UserOpenID]
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> OpenMallCard(string q)
        {
            var uid = await GetUID();
            if (uid > 0)
            {
                ViewBag.UID = uid;
            }
            return View();
        }
        public ActionResult CenterTop()//个人中心 个人信息
        {
            return View();
        }
        public ActionResult CenterProgress()//个人中心 升级
        {
            return View();
        }

    }
}