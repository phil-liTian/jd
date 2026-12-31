using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.Deposit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class BFCController : BaseController
    {
        //我的储蓄卡
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult HomeElement()
        {
            return View();
        }

        /// <summary>
        /// 积分抵现动态二维码
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult ExCode()
        {
            return View();
        }

        /// <summary>
        /// 个人中心定制头部
        /// </summary>
        /// <returns></returns>
        public ActionResult CenterTopV2()
        {
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult HomeTopV2()
        {
            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> Rights()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> Equilty()//权益详情
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> Raiders()//升级攻略
        {
            return View();
        }

    }
}