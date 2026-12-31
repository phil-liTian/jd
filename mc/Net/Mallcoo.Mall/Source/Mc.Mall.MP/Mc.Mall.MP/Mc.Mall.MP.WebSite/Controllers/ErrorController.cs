using System.Web.Mvc;

namespace Mc.Mall.MP.WebSite.Controllers
{
    /// <summary>
    /// 自定义错误页（不继承 BaseController，避免登录校验拦截）
    /// </summary>
    public class ErrorController : Controller
    {
        public ActionResult Index()
        {
            Response.TrySkipIisCustomErrors = true;
            return View("~/Views/Home/Error.cshtml");
        }
    }
}
