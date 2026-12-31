using Mc.Custom.MP.WebSite.Controllers;
using Mc.Custom.MP.WebSite.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Filters
{
    /// <summary>
    /// BI权限判断
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckBIPermissionAttribute : ActionFilterAttribute
    {
        public BIPermissionList Permission { get; set; }

        #region 构造函数

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="permission">权限</param>
        public CheckBIPermissionAttribute(BIPermissionList permission)
            : this()
        {
            Permission = permission;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CheckBIPermissionAttribute()
        {
            Order = 16;
        }

        #endregion

        /// <summary>
        /// OnActionExecuting
        /// </summary>
        /// <param name="filterContext"></param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var control = filterContext.Controller as BaseController;
            bool hasPermission = CheckLoginUtil.IsHasPermission(Permission, control.Identity.MallID, control.Identity.CMSUser.ID);
            if (!hasPermission)
            {
                if (filterContext.HttpContext.Request.IsAjaxRequest())
                {
                    System.Web.HttpContext.Current.Response.ContentType = "application/json; charset=utf-8";
                    System.Web.HttpContext.Current.Response.Write(JsonConvert.SerializeObject(new { success = false, e = "没有此权限！" }));
                    System.Web.HttpContext.Current.Response.End();
                }
                else
                {
                    CommonBLL.GotoError(1, "没有此权限！");
                }
                filterContext.Result = new EmptyResult();
            }

            base.OnActionExecuting(filterContext);
        }

      
    }
}