using Mc.Promotion.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;

namespace Mc.Promotion.MP.WebSite.Filter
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
            this.Permission = permission;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="permission">权限</param>
        /// <param name="RedirectType"></param>
        public CheckPermissionAttribute(PermissionList[] permission, string redirectType)
            : this()
        {
            this.Permission = permission;
            this.RedirectType = redirectType;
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
            bool hasPermission = Util.CheckLoginUtil.IsHasPermission(Permission);

            if (Permission != null && Permission.Length > 0 && !hasPermission)
            {
                PermissionMsg = !string.IsNullOrEmpty(PermissionMsg) ? PermissionMsg : "登录超时或没有此权限！";
                //if (filterContext.HttpContext.Request.IsAjaxRequest() || string.Equals(RedirectType, "json", StringComparison.InvariantCultureIgnoreCase))
                if (filterContext.HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest" || string.Equals(RedirectType, "json", StringComparison.InvariantCultureIgnoreCase))
                {
                    //System.Web.HttpContext.Current.Response.ContentType = "application/json; charset=utf-8";
                    //System.Web.HttpContext.Current.Response.Write(JsonConvert.SerializeObject(new { success = false, e = PermissionMsg }));
                    //System.Web.HttpContext.Current.Response.End();
                    filterContext.HttpContext.Response.ContentType = "application/json; charset=utf-8";
                    filterContext.HttpContext.Response.WriteAsync(JsonConvert.SerializeObject(new { success = false, e = PermissionMsg })).GetAwaiter().GetResult();

                }
                else
                {
                    //RedirectUrl = !string.IsNullOrEmpty(RedirectUrl) ? RedirectUrl : "/login";
                    Util.CommonBLL.GotoError(1, PermissionMsg);
                }
                filterContext.Result = new EmptyResult();
            }

            base.OnActionExecuting(filterContext);
        }


    }
}
