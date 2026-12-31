using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Controllers;
using Mallcoo.LiteApp.MP.Core;
using Mc.MPUserIdentity.Code;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;

namespace Mallcoo.LiteApp.MP.Filters
{
    /// <summary>
    /// 权限判断
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckPermissionAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 权限
        /// </summary>
        public LiteAppPermissionList? Permission { get; set; }

        /// <summary>
        /// 信息
        /// </summary>
        public string PermissionMsg { get; set; }

        /// <summary>
        /// 跳转地址
        /// </summary>
        public string RedirectUrl { get; set; }

        /// <summary>
        /// 跳转类型
        /// </summary>
        public string RedirectType { get; set; }

        #region 构造函数

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="permission">权限</param>
        public CheckPermissionAttribute(LiteAppPermissionList permission)
        {
            this.Permission = permission;
            Order = 15;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="permission">权限</param>
        /// <param name="redirectType"></param>
        public CheckPermissionAttribute(LiteAppPermissionList permission, string redirectType)
        {
            this.Permission = permission;
            this.RedirectType = redirectType;
            Order = 15;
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
            if (Permission.HasValue && !CheckLoginUtil.IsHasPermission(Permission.Value))
            {
                PermissionMsg = !string.IsNullOrEmpty(PermissionMsg) ? PermissionMsg : "登录超时或没有此权限！";

                if (string.Equals(RedirectType, "json", StringComparison.InvariantCultureIgnoreCase))
                {
                    System.Web.HttpContext.Current.Response.ContentType = "application/json; charset=utf-8";
                    System.Web.HttpContext.Current.Response.Write(JsonConvert.SerializeObject(new { Code = CodeEnum.PermissionDenied, Message = PermissionMsg }));
                    System.Web.HttpContext.Current.Response.End();
                    filterContext.Result = new EmptyResult();
                }
                else
                {
                    filterContext.Result = WebConfig.GotoError(1, PermissionMsg);
                }

            }

            base.OnActionExecuting(filterContext);
        }

    }
}