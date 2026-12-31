using Microsoft.AspNetCore.Mvc;

namespace Mc.CatCoupon.MP.WebSite.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        #region 错误页面

        /// <summary>
        /// 此处提供一个错误页面
        /// </summary>
        /// <returns></returns>
        public ActionResult Error(string msg)
        {
            ViewData["msg"] = msg;
            return View();
        }

        #endregion
    }
}