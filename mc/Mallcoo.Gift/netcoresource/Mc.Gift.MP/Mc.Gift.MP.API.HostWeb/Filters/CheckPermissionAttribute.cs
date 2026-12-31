using Mc.Gift.MP.API.HostWeb.Util;
using Mc.Gift.MP.ContractModel.Base;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using System.Text;

namespace Mc.Gift.MP.API.HostWeb.Filters
{
    /// <summary>
    /// 权限
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckPermissionAttribute: ActionFilterAttribute
    {
        /// <summary>
        /// 
        /// </summary>
        public PermissionList[] Permission { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string PermissionMsg { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string RedirectUrl { get; set; }
        /// <summary>
        /// 
        /// </summary>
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
        /// <param name="redirectType"></param>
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
        public override async Task OnActionExecutionAsync(ActionExecutingContext filterContext, ActionExecutionDelegate next)
        {
            var response = filterContext.HttpContext.Response;
            //post请求判断参数中是否有mallID,如果有，则判断有没有权限
            if (Permission != null && Permission.Length > 0)
            {
                bool hasPermission = CheckLoginUtil.IsHasPermission(Permission);
                if (!hasPermission) {
                    response.ContentType = "application/json; charset=utf-8";
                    var bytes = System.Text.Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(new { m = 1002, e = "没有此权限", d = "" }));
                    response.Body.Write(bytes, 0, bytes.Length);
                    response.Body.Flush();
                    filterContext.Result = new EmptyResult();
                }
            }
            await base.OnActionExecutionAsync(filterContext, next);
        }

    }
}
