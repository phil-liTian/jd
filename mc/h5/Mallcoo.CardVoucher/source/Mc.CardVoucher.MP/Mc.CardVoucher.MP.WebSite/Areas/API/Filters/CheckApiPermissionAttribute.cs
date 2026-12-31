using Mc.CardVoucher.MP.WebSite.Core;
using Mc.MPUserIdentity.Code;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;

namespace Mc.CardVoucher.MP.WebSite.Areas.API.Filters
{
    /// <summary>
    /// 权限判断
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckApiPermissionAttribute : ActionFilterAttribute
    {
        public PermissionList[] Permission { get; set; }

        #region 构造函数

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="permission">权限</param>
        public CheckApiPermissionAttribute(params PermissionList[] permission)
        {
            this.Permission = permission;
        }

        #endregion

        public override void OnActionExecuting(ActionExecutingContext actionContext)
        {
            if (Permission != null && !CheckLoginUtil.IsHasPermission(Permission))
            {
                System.Web.HttpContext.Current.Response.ContentType = "application/json";
                System.Web.HttpContext.Current.Response.Write(JsonConvert.SerializeObject(new { Code = CodeEnum.PermissionDenied, Message = "登录超时或没有此权限！" }));
                System.Web.HttpContext.Current.Response.End();
                actionContext.Result = new EmptyResult();
            }

            base.OnActionExecuting(actionContext);
        }
    }
}