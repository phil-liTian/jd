using Mc.OpenPlatform.MP.WebSite.Core;
using Mc.OpenPlatform.MP.WebSite.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.OpenPlatform.MP.WebSite.Controllers
{
    public class BaseAppTypeController : BaseController
    {
        /// <summary>
        /// 基础信息列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.op_BaseAppTypeList)]
        public ActionResult List()
        {
            return View();
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.op_BaseAppTypeEdit)]
        public ActionResult Edit(long? Id)
        {
            ViewBag.Title = "新增基础应用类型";
            if (Id.HasValue && Id.Value > 0)
            {
                ViewBag.Title = "编辑基础应用类型";
                ViewBag.AppTypeID = Id.Value;
            }
            return View();
        }
        
    }
}