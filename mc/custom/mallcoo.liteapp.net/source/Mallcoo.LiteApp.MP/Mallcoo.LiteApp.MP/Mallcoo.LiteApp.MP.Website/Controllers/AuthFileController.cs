using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers
{
    /// <summary>
    /// 认证文件管理
    /// </summary>
    public class AuthFileController : BaseController
    {
        /// <summary>
        /// 认证文件管理
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.AuthFileList)]
        public ActionResult List()
        {
            return View();
        }


        /// <summary>
        /// 认证文件新增
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.AuthFileEdit)]
        public ActionResult Add(long configId = 0)
        {
            return View(configId);
        }
    }
}