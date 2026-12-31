using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Controllers
{
    public class AppRedirectController : BaseController
    {
        // GET: AppRedirect
        public ActionResult ChangePage()
        {
            ViewBag.Title = "app跳转小程序";
            return View();
        }

    }
}