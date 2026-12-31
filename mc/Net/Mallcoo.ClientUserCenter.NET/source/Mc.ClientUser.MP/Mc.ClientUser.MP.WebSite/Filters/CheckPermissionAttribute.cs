using Mallcoo.AspNetCore.MP;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.WebSite.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;

namespace Mc.ClientUser.MP.WebSite.Filters
{
    /// <summary>
    /// 权限判断
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckPermissionAttribute : ActionFilterAttribute
    {
        public PermissionList[] Permission { get; set; }
        public string PermissionMsg { get; set; }
        //public string RedirectUrl { get; set; }
        public string RedirectType { get; set; }

        public int SiteID { get; set; }
        #region 构造函数

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="permission">权限</param>
        public CheckPermissionAttribute(params PermissionList[] permission)
            : this()
        {
            this.Permission = permission;
            SiteID = 5;
        }

        public CheckPermissionAttribute(PermissionList permission, int siteID)
          : this()
        {
            this.Permission = new PermissionList[1] { permission };
            this.SiteID = siteID;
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
            SiteID = 5;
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
            bool hasPermission = Util.CheckLoginUtil.IsHasPermission(Permission, SiteID);

            if (Permission != null && Permission.Length > 0 && !hasPermission)
            {
                PermissionMsg = !string.IsNullOrEmpty(PermissionMsg) ? PermissionMsg : "登录超时或没有此权限！";
                if (filterContext.HttpContext.Request.IsAjaxRequest() || string.Equals(RedirectType, "json", StringComparison.InvariantCultureIgnoreCase))
                {
                    System.Web.HttpContext.Current.Response.ContentType = "application/json";
                    System.Web.HttpContext.Current.Response.Write(JsonConvert.SerializeObject(new { success = false, e = PermissionMsg }));
                    System.Web.HttpContext.Current.Response.End();
                    filterContext.Result = new EmptyResult();
                }
                else
                {
                    var mallID = filterContext.HttpContext.Request.TryGetValue("mallID");
                    var groupID = filterContext.HttpContext.Request.TryGetValue("groupID");
                    // RedirectUrl = !string.IsNullOrEmpty(RedirectUrl) ? RedirectUrl : "/login";
                    filterContext.Result = Util.CommonBLL.GotoError(1, PermissionMsg, mallID, groupID);
                }
            }

            base.OnActionExecuting(filterContext);
        }
    }
}
