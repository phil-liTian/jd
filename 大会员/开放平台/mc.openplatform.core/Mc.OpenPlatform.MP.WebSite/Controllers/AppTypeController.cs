using Mc.OpenPlatform.MP.Service.Basic;
using Mc.OpenPlatform.MP.WebSite.Core;
using Mc.OpenPlatform.MP.WebSite.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.OpenPlatform.MP.WebSite.Controllers
{
    public class AppTypeController : BaseController
    {
        /// <summary>
        /// 应用类型
        /// </summary>
        private static AppTypeService appTypeSer = new AppTypeService();

        /// <summary>
        /// 应用类型列表
        /// </summary>
        /// <param name="DevID">开发者ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.op_AppTypeList)]
        public ActionResult List(long DevID)
        {
            ViewBag.DevID = DevID;
            return View();
        }

        /// <summary>
        /// 应用类型编辑
        /// </summary>
        /// <param name="Id">Id</param>
        /// <param name="DevID">开发者ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.op_AppTypeEdit)]
        public ActionResult Edit(long? Id,long DevID)
        {
            ViewBag.DevID = DevID;
            ViewBag.Title = "新增应用类型";
            ViewBag.AppTypeID = 0;
            if (Id.HasValue && Id.Value>0)
            {
                //查询应用类型名称
                ViewBag.AppTypeID = Id.Value;
                ViewBag.Title = "修改应用类型";
            }
            return View();
        }
    }
}