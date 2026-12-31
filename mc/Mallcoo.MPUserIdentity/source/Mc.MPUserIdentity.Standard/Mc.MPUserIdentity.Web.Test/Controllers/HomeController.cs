using Mc.MPUserIdentity.AuthService.Client;
using Mc.MPUserIdentity.Web.Test.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Mc.MPUserIdentity.Web.Test.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            ViewData["Message"] = "Your application description page.";

            return View();
        }

        //[CheckToken("https://passport.mp-t.mallcoo.cn/", "http://mpat1.mp-t.mallcoo.cn/",order:10,enableAuthorization:true)]
        public IActionResult Contact()
        {
            var user = WebSiteAuth.GetLoginUser();

            if (user != null)
            {
                ViewBag.UserInfo = string.Format("Account:{0}|Name:{1}", user.Name, user.RealName);
            }
            else
            {
                ViewBag.UserInfo = "Has no user info! please login first";
            }
            

            ViewData["Message"] = "Your contact page.";

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
