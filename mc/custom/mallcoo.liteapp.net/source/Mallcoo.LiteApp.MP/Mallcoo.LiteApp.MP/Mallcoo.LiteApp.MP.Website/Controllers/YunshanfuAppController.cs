using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Filters;
using Mallcoo.LiteApp.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers
{
    /// <summary>
    /// 云闪付controller
    /// </summary>
    public class YunshanfuLiteAppController : BaseController
    {
        private YunshanfuMiniAppService miniAppService = new YunshanfuMiniAppService();

        /// <summary>
        /// 小程序列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.LiteAppList)]
        public ActionResult List()
        {
            return View();
        }

        /// 新增小程序
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.LiteAppEdit)]
        public ActionResult Add(long miniAppId = 0)
        {
            return View(miniAppId);
        }
    }
}