using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers
{
    public class TimeslogController : BaseController
    {
        /// <summary>
        /// 小程序异常列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.LiteAppList)]
        public ActionResult List(int id)
        {
            return View(id);
        }
    }
}