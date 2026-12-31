using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    //深圳 华润 万象汇
    public class HRWXHController : BaseController
    {

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> Index()
        {
            //if ((await GetUID()) == 0)
            //{
            //    return RedirectLogin();
            //}

            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> Transition()//暂时不用
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }

            return View();
        }

    }
}