using Microsoft.AspNetCore.Mvc;

namespace Mc.Tuan.ClientApp.WebSite.Controllers
{
    public class TestController : BaseController
    {
        public ActionResult Index()
        {
            return View();
        }
    }
}
