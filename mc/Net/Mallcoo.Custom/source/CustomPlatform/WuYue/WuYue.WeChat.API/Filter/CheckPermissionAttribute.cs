using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using WuYue.WeChat.API.Util;
using WuYue.WeChat.Dict;

namespace WuYue.WeChat.API.Filter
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
            //Order = 19;
        }

        #endregion

        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            bool hasPermission = CheckLoginUtil.IsHasPermission(string.Join(",", Permission.Select(o => o.GetDesc())));

            if (Permission != null && Permission.Length > 0 && !hasPermission)
            {
                PermissionMsg = !string.IsNullOrEmpty(PermissionMsg) ? PermissionMsg : "没有此权限！";
                System.Web.HttpContext.Current.Response.StatusCode = 200;
                System.Web.HttpContext.Current.Response.ContentType = "application/json; charset=utf-8";
                System.Web.HttpContext.Current.Response.Headers.Add("Access-Control-Allow-Origin", "*");
                System.Web.HttpContext.Current.Response.Write(JsonConvert.SerializeObject(new ContractModel.ResponseModel { Code = -2, Message = PermissionMsg }));
                System.Web.HttpContext.Current.Response.End();
                //actionContext.Response = new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK);
                
            }
            base.OnActionExecuting(actionContext);
        }
    }
}