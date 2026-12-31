using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class WSController : BaseController
    {
        // GET: WS 武商积点
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult PointList()
        {
            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult PointSign()
        {
            return View();
        }
        /// <summary>
        /// 【会员领券定制】
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult MemberTicket()
        {
            return View();
        }

        /// <summary>
        /// 券列表
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult TicketList()
        {
            return View();
        }

        /// <summary>
        /// 券详情
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult TicketDetail()
        {
            return View();
        }
        /// <summary>
        ///换绑中间页
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult ChangeCard() 
        {
            return View();
        }
    }
}