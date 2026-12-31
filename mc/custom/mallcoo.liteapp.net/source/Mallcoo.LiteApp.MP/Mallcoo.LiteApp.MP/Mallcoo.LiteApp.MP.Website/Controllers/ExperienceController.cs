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
    /// 体验者管理
    /// </summary>
    public class ExperienceController : BaseController
    {
        /// <summary>
        /// 体验者
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.ExperienceEdit)]
        public ActionResult Add()
        {
            return View();
        }
    }
}