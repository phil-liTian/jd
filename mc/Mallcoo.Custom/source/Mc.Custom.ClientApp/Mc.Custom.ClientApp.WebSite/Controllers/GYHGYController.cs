using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class GYHGYController : BaseController
    {
        [HttpGet]
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]
        public ActionResult MatchFaceId()
        {
            return View();
        }

        [HttpGet]
        //[Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult CenterTop()
        {
            return View();
        }
    }
}