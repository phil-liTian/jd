using Mc.OpenPlatform.MP.WebSite.Core;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;

namespace Mc.OpenPlatform.MP.WebSite.Filters
{
    /// <summary>
    /// 权限判断
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckPermissionThirdPartyAttribute : ActionFilterAttribute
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
        public CheckPermissionThirdPartyAttribute(params PermissionList[] permission)
        {
            this.Permission = permission;
            Order = 15;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="permission">权限</param>
        /// <param name="RedirectType"></param>
        public CheckPermissionThirdPartyAttribute(PermissionList[] permission, string redirectType)
        {
            this.Permission = permission;
            this.RedirectType = redirectType;
            Order = 15;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CheckPermissionThirdPartyAttribute()
        {
            Order = 15;
        }

        #endregion

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Permission != null && !CheckLoginUtil.IsHasShopPermission(Permission))
            {
                PermissionMsg = !string.IsNullOrEmpty(PermissionMsg) ? PermissionMsg : "登录超时或没有此权限！";
                if (string.Equals(RedirectType, "json", StringComparison.InvariantCultureIgnoreCase))
                {
                    filterContext.HttpContext.Response.ContentType = "application/json; charset=utf-8";
                    filterContext.HttpContext.Response.WriteAsync(JsonConvert.SerializeObject(new { Code = MPUserIdentity.Code.CodeEnum.PermissionDenied, Message = PermissionMsg })).GetAwaiter().GetResult();
                    filterContext.Result = new EmptyResult();
                }
                else
                {
                    RedirectUrl = !string.IsNullOrEmpty(RedirectUrl) ? RedirectUrl : WebConfig.Site_Passport;
                    WebConfig.GotoError(1, PermissionMsg);
                }
                filterContext.Result = new EmptyResult();
            }

            base.OnActionExecuting(filterContext);
        }
    }
}