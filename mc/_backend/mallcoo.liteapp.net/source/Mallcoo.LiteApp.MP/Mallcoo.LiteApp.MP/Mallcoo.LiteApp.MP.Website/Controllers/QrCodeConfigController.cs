using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers
{
    public class QrCodeConfigController : BaseController
    {

        /// <summary>
        /// 二维码域名配置列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.QRCodeConfigList)]
        public ActionResult List()
        {
            return View();
        }

        /// <summary>
        /// 二维码域名配置编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.QRCodeConfigEdit)]
        public ActionResult Add(string configId = "")
        {
            ViewBag.configId = configId;
            return View();
        }

    }
}