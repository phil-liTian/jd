using Mc.Custom.MP.WebSite.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Custom.MP.Controllers
{
    public class HomeController : BaseController
    {
        /// <summary>
        /// 出错咯
        /// </summary>
        /// <returns></returns>
        public ActionResult Error(string msg = "")
        {
            ViewBag.Msg = msg;
            return View();
        }
    }
}
