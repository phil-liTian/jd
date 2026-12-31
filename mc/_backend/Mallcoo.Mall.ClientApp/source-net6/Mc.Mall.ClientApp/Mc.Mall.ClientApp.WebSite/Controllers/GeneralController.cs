using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    public class GeneralController : Controller
    {
        public IActionResult BusinessCircle(long mid)
        {
            if(mid == 12799)
            {
                return Redirect("https://m.mallcoo.cn/a/custom/12799/other/scan");
            }
            else
            {
                return View();
            }
        }
    }
}
