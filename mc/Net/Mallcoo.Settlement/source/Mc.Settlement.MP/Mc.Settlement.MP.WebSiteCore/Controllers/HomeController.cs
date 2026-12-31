using Mc.Settlement.MP.WebSite.Filter;
using Mc.Settlement.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Settlement.MP.WebSite.Controllers
{
    public class HomeController : BaseController
    {
        /// <summary>
        /// 出错咯
        /// </summary>
        /// <returns></returns>
        public ActionResult Error()
        {
            return View();
        }
        [CheckPermission(PermissionList.SettlementList)]
        public ActionResult Index() {
            return View();
        }
      
    }
}