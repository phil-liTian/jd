using Microsoft.AspNetCore.Mvc;

namespace Mc.CatCoupon.ClientApp.WebSite.Areas.API.Controllers
{
    public class TestController : ApiControllerBase
    {
        // GET: Test
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }
    }
}