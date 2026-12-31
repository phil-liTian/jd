using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 表明此页面为统一的过期页面，需要小程序升级才能支持
    /// route中包含多种操作
    /// </summary>
    public class OldVersionController : BaseController
    {
        /// <summary>
        /// 默认页面
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            return View();
        }
    }
}