using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    public class TestController : Controller
    {
        [HttpGet]
        [HttpPost]
        public string Invoke()
        {
            return "OK";
        }
    }
}
