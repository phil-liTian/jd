using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers
{
    public class WxMiniAppCommonDomainController : BaseController
    {
        /// <summary>
        /// 小程序通用域名列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.LiteAppList)]
        public ActionResult List()
        {
            return View();
        }

    }
}