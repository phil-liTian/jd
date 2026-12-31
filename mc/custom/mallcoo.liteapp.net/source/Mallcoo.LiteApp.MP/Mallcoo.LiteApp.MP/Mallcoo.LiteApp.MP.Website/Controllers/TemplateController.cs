using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers
{
    /// <summary>
    /// 模板管理
    /// </summary>
    public class TemplateController : BaseController
    {
        /// <summary>
        /// 模板列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.TemplateList)]
        public ActionResult List()
        {
            return View();
        }
        
        /// <summary>
        /// 模板列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.TemplateList)]
        public ActionResult AliList()
        {
            return View();
        }

        /// <summary>
        /// 新增或编辑模板
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.TemplateList)]
        public ActionResult Add(long templateid = 0)
        {
            return View(templateid);
        }

        /// <summary>
        /// 新增或编辑模板
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.TemplateList)]
        public ActionResult AddAli(long templateid = 0)
        {
            return View(templateid);
        }

        /// <summary>
        /// 草稿管理
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.TemplateList)]
        public ActionResult Draft()
        {
            return View();
        }

        /// <summary>
        /// 草稿管理
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.TemplateList)]
        public ActionResult AliDraft()
        {
            return View();
        }

    }
}