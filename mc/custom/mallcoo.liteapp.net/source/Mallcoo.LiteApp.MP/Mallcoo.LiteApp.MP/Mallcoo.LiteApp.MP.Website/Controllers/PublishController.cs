using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers
{
    /// <summary>
    /// 发布管理
    /// </summary>
    public class PublishController : BaseController
    {
        /// <summary>
        /// 模板列表
        /// </summary>
        /// <returns></returns>
        //[CheckPermission(LiteAppPermissionList.TemplateList)]
        public ActionResult List()
        {
            return View();
        }

        public ActionResult ProcessList(long publishId)
        {
            ViewBag.PublishId = publishId;
            return View();
        }

        public ActionResult ConfigEdit(string configFileNameType)
        {
            ViewBag.ConfigFileNameType = configFileNameType;
            return View();
        }
    }
}
