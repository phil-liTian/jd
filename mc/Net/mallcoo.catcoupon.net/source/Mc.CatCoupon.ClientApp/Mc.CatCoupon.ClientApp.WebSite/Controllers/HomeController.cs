using Microsoft.AspNetCore.Mvc;

namespace Mc.CatCoupon.ClientApp.WebSite.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Title = "Home Page";

            return View();
        }
    }
}
