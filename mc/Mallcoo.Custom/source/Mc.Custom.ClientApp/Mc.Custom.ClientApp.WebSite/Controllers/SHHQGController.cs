using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class SHHQGController : BaseController
    {
        // GET: SHHQG
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> VirtualCardList()
        {
            var Uid = await GetUID();
            if (Uid == 0)
            {
                return RedirectLogin();
            }
            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> VirtualCardBind()
        {
            var Uid = await GetUID();
            if (Uid == 0)
            {
                return RedirectLogin();
            }
            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> VirtualCardBindSuc()
        {
            var Uid = await GetUID();
            if (Uid == 0)
            {
                return RedirectLogin();
            }
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> VirtualCardDetail()
        {
            var Uid = await GetUID();
            if (Uid == 0)
            {
                return RedirectLogin();
            }
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> VirtualCardPay()
        {
            var Uid = await GetUID();
            if (Uid == 0)
            {
                return RedirectLogin();
            }
            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> VirtualCardPayResult()
        {
            var Uid = await GetUID();
            if (Uid == 0)
            {
                return RedirectLogin();
            }
            return View();
        }
        /// <summary>
        /// 选择商场
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult SelectMall() 
        {
            return View();
        }
    }
}