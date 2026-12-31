using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.CardVoucher.MP.WebSite.Controllers
{
    public class ModuleController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            #region 解决跨域问题
            Core.WebConfig.CrossDomain(filterContext.HttpContext.Request, filterContext.HttpContext.Response);
            #endregion
            base.OnActionExecuting(filterContext);
        }

        // GET: Module
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult ShopShow()
        {
            return View();
        }

        /// <summary>
        /// 核销商场
        /// </summary>
        /// <returns></returns>
        public ActionResult MallShow(long mgroupID = 0)
        {
            ViewBag.mgroupID = mgroupID;
            return View();
        }
    }
}