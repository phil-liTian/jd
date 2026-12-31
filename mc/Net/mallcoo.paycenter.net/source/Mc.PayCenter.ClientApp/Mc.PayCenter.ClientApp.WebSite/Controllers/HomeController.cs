using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ClientApp.WebSite.Controllers
{
    public class HomeController : Controller
    {
        const string errorMessage = "非常抱歉，系统异常（Internal Server Error）";


        // GET: Home
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 异常页面
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        public ActionResult Error(string content = errorMessage)
        {
            return View(content);
        }
    }
}