using Mc.Mobile.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;

namespace Mc.PayCenter.ClientApp.WebSite.Controllers
{
    public class TestController : BaseController
    {
        // GET: Test
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult UrlTest()
        {
            ViewData["GetAbsoluteUri"] = SiteCommon.GetAbsoluteUri(Request);

            //UrlHelper h = new UrlHelper(Request.HttpContext);

            //ViewData["RelativeAction"] = SiteCommon.RelativeAction(h, "Index", "PayResult", new Dictionary<string, string> { { "id", "123" } }, Request);
            ViewData["GetCurrentDomain"] = SiteCommon.GetCurrentDomain(Request);
            ViewData["GetRelativeUri"] = SiteCommon.GetRelativeUri(Request);
            ViewData["GetRootUrl"] = SiteCommon.GetRootUrl(Request);
            return View();
        }
    }
}