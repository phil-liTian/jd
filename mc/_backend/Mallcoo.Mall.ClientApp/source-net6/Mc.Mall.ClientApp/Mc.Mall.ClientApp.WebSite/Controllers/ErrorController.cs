using Mc.ClientUser.Auth.CacheClient;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 错误提示页
    /// </summary>
    public class ErrorController : BaseController
    {
        /// <summary>
        /// 错误页
        /// </summary>
        /// <returns></returns>
        public ActionResult Index(string msg)
        {
            ViewBag.Msg = msg;
            return View();
        }
    }
}