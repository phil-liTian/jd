using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using Mc.MPUserIdentity.Enum;
using Mc.MPUserIdentity.ContractModel;
using Mc.Park.Enum;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.MP.WebSite.Filters
{
    /// <summary>
    /// 权限判断
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckPermissionAttribute : ActionFilterAttribute
    {
        public ParkPermission[] Permission { get; set; }
        public string PermissionMsg { get; set; }
        public string RedirectUrl { get; set; }
        public string RedirectType { get; set; }
        public int SiteID { get; set; }

        #region 构造函数

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="permission">权限</param>
        public CheckPermissionAttribute(params ParkPermission[] permission)
            : this()
        {
            this.Permission = permission;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="permission">权限</param>
        /// <param name="RedirectType"></param>
        public CheckPermissionAttribute(ParkPermission[] permission, string redirectType)
            : this()
        {
            this.Permission = permission;
            this.RedirectType = redirectType;
        }

        /// <summary>
        /// 其他站点
        /// </summary>
        /// <param name="permission"></param>
        /// <param name="siteID"></param>
        public CheckPermissionAttribute(int siteID,params ParkPermission[] permission)
            : this()
        {
            this.SiteID = siteID;
            this.Permission = permission;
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
            //CMSUser user = CMSUserBLL.LoginUser();
            //string.Join(",", Permission.to<string>());
            bool hasPermission = false;
            if (SiteID > 0)
                hasPermission = Util.CheckLoginUtil.IsHasPermission(string.Join(",", Permission),SiteID);
            else
                hasPermission = Util.CheckLoginUtil.IsHasPermission(string.Join(",", Permission));

            if (Permission != null && Permission.Length > 0 && !hasPermission)
            {
                PermissionMsg = !string.IsNullOrEmpty(PermissionMsg) ? PermissionMsg : "登录超时或没有此权限！";
                if (filterContext.HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest" || string.Equals(RedirectType, "json", StringComparison.InvariantCultureIgnoreCase))
                {
                    filterContext.HttpContext.Response.ContentType = "application/json; charset=utf-8";
                    filterContext.HttpContext.Response.WriteAsync(JsonConvert.SerializeObject(new { success = false, e = PermissionMsg })).GetAwaiter().GetResult();
                   
                }
                else
                {
                    RedirectUrl = !string.IsNullOrEmpty(RedirectUrl) ? RedirectUrl : "/login";
                    Util.CommonBLL.GotoError(1, PermissionMsg);
                }
                filterContext.Result = new EmptyResult();
            }

            base.OnActionExecuting(filterContext);
        }
    }
}