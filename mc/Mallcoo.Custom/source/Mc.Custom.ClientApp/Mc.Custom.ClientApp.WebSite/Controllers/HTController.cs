using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 红唐购物中心
    /// </summary>
    public class HTController : BaseController
    {
        #region 储值卡定制
        /// <summary>
        /// 首页 
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> Index()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }

        /// <summary>
        /// 储值卡绑定
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Bind()
        {
            return View();
        }

        /// <summary>
        /// 储值卡绑定结果页面
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult BindResult()
        {
            return View();
        }

        /// <summary>
        /// 储值卡支付
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Pay(int t = 1)
        {
            ViewBag.Type = t;
            return View();
        }

        /// <summary>
        /// 消费记录
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult ConsumeList()
        {
            return View();
        }

        /// <summary>
        /// 流水明细
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult FlowList()
        {
            return View();
        }

        /// <summary>
        /// 充值
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> Recharge()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> RechargeResult()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }
        #endregion
    }
}