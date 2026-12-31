using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers
{
    /// <summary>
    /// 配置文件管理
    /// </summary>
    public class ConfigController : BaseController
    {
        /// <summary>
        /// 配置列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.LiteAppConfigList)]
        public ActionResult List()
        {
            return View();
        }


        /// <summary>
        /// 新增配置文件
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.LiteAppConfigEdit)]
        public ActionResult AddConfig(long configId = 0)
        {
            return View(configId);
        }
    }
}