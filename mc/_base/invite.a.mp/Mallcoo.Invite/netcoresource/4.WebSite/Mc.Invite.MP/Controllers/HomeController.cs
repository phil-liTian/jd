using Mc.Invite.MP.WebSite.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Invite.MP.Controllers
{
    public class HomeController : BaseController
    {
        /// <summary>
        /// 出错咯
        /// </summary>
        /// <returns></returns>
        public ActionResult Error(string msg = "发生异常")
        {
            ViewData["msg"] = msg;
            return View();
        }
    }
}
