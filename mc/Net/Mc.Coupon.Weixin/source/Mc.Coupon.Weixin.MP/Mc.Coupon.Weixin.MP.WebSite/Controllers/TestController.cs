using System.Web.Mvc;

namespace Mc.Coupon.Weixin.MP.WebSite.Controllers
{
    public class TestController : Controller
    {
        // GET: Test
        public string Invoke()
        {
            return "OK";
        }

        public string Test()
        {
            return "Test OK";
        }
    }
}