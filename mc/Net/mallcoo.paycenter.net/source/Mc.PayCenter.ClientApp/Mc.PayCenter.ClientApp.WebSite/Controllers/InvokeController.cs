using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ClientApp.WebSite.Controllers
{
    public class InvokeController : Controller
    {
        // GET: Invoke
        [HttpGet]
        public ActionResult Index()
        {
            return Content("OK");
        }
    }
}