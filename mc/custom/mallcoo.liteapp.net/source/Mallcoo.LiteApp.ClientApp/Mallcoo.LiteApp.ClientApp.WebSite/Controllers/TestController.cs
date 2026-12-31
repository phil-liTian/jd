using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Controllers
{
    public class TestController : Controller
    {
        // GET: Test
        [HttpGet]
        public string Invoke()
        {
            return "OK1111";
        }
    }
}