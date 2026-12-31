using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class CSJMCityController : Controller
    {
        // GET: CSJMCity
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Index()
        {
            return View();
        }
    }
}