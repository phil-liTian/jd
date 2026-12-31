
using Mallcoo.Pos.MP.ContractModel;
using Mc.Content.Code;
using Mc.Content.MG.ClientApp.WebSite.Util;
using Newtonsoft.Json;
using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.Content.MG.ClientApp.WebSite.Filters
{
    /// <summary>
    /// 权限判断
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckPermissionAttribute : ActionFilterAttribute
    {
        public PermissionList[] Permission { get; set; }
        public string PermissionMsg { get; set; }
        public string RedirectUrl { get; set; }
        public string RedirectType { get; set; }

        #region 构造函数

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="permission">权限</param>
        public CheckPermissionAttribute(params PermissionList[] permission)
            : this()
        {
            Permission = permission;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="permission">权限</param>
        /// <param name="RedirectType"></param>
        public CheckPermissionAttribute(PermissionList[] permission, string redirectType)
            : this()
        {
            Permission = permission;
            RedirectType = redirectType;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CheckPermissionAttribute()
        {
            Order = 15;
        }

        #endregion

        /// <summary>
        /// OnActionExecuting
        /// </summary>
        /// <param name="filterContext"></param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            bool hasPermission = CheckLoginUtil.IsHasPermission(Permission);

            if (Permission != null && Permission.Length > 0 && !hasPermission)
            {
                PermissionMsg = !string.IsNullOrEmpty(PermissionMsg) ? PermissionMsg : "登录超时或没有此权限！";
                if (filterContext.HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest" || string.Equals(RedirectType, "json", StringComparison.InvariantCultureIgnoreCase))
                {
                    filterContext.Result = new JsonResult(new { success = false, e = PermissionMsg })
                    {
                        ContentType = "application/json; charset=utf-8"
                    };
                }
                else
                {
                    RedirectUrl = !string.IsNullOrEmpty(RedirectUrl) ? RedirectUrl : "/login";
                    CommonBLL.GotoError(1, PermissionMsg);
                }
                filterContext.Result = new EmptyResult();
                return;
            }

            base.OnActionExecuting(filterContext);
        }
    }
}