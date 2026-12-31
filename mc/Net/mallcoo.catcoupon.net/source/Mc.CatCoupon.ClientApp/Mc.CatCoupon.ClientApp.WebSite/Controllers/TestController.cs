using Microsoft.AspNetCore.Mvc;

namespace Mc.CatCoupon.ClientApp.WebSite.Controllers
{
    public class TestController : Controller
    {
        // GET: Test
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }
    }
}