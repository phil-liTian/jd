using Mc.Invite.MP.Util;
using Mc.Invite.MP.WebSite.Controllers;
using Mc.Invite.MP.WebSite.Util;
using Mc.MPUserIdentity.Code;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using System.Security.Policy;
using System.Web;

namespace Mc.Invite.MP.WebSite.Filters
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
        public int SiteId { get; set; }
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


        public CheckPermissionAttribute(int siteId, params PermissionList[] permission)
           : this()
        {
            SiteId = siteId;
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
            base.OnActionExecuting(filterContext);
            if (!CheckLoginUtil.IsHasPermission(Permission,SiteId))
            {
                string msg = !string.IsNullOrEmpty(PermissionMsg) ? PermissionMsg : "没有权限！";
                if (string.Equals(RedirectType, "json", StringComparison.InvariantCultureIgnoreCase))
                {
                    System.Web.HttpContext.Current.Response.ContentType = "application/json";
                    System.Web.HttpContext.Current.Response.Write(JsonConvert.SerializeObject(new { Code = CodeEnum.PermissionDenied, Message = PermissionMsg }));
                    System.Web.HttpContext.Current.Response.End();
                    filterContext.Result = new EmptyResult();
                }
                else
                {
                    var controller = filterContext.Controller as BaseController;
                    if (controller != null)
                    {
                        filterContext.Result = controller.RedirectError(1, "你无权访问该页面！");
                    }
                    else
                    {
                        filterContext.Result = new RedirectResult(WebConfig.SiteDomain_Current + string.Format("oam/Permission/NoPermission?type=2&msg={0}", HttpUtility.UrlEncode("你无权访问该页面！")));

                    }
                }
            }
        }
    }
}