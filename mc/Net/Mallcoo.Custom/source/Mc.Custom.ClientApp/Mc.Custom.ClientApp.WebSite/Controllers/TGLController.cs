using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class TGLController : BaseController
    {
        // GET: TGL
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> SurveyIndex()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            ViewBag.MallId = MallID;
            return View();
        }
        /// <summary>
        /// 问卷返回
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult SurveyResult()
        {
            return View();
        }

        /// <summary>
        /// 太古里 销售单详情
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult SaleDetail()
        {
            return View();
        }

        /// <summary>
        /// 太古里 销售单详情
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult SurveyGroupIndex()
        {
            return View();
        }
    }

   
}