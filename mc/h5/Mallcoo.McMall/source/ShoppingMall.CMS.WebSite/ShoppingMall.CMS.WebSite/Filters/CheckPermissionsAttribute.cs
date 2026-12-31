using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Controllers;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShoppingMall.CMS.WebSite.Filters
{

    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckPermissionsAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 权限 
        /// </summary>
        public PermissionType[] Permissions { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string PermissionMsg { get; set; }
        /// <summary>
        /// RedirectType
        /// </summary>
        public string RedirectType { get; set; }


        /// <summary>
        /// 跳转地址
        /// </summary>
        public string RedirectUrl { get; set; }


        #region 构造函数



        /// <summary>
        /// 
        /// </summary>
        /// <param name="permissions"></param>
        public CheckPermissionsAttribute(params PermissionType[] permissions)
        {
            this.Permissions = permissions;
            Order = 15;
            //this.RedirectType = "json";
        }


   

        /// <summary>
        /// 构造函数
        /// </summary>
        public CheckPermissionsAttribute()
        {
            //this.RedirectType = "json";
        }

        #endregion

        /// <summary>
        /// OnActionExecuting
        /// </summary>
        /// <param name="actionContext"></param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var controller = filterContext.Controller as BaseController;
            if (this.Permissions != null && this.Permissions.Length > 0)
            {
                var flag = false;
                foreach (var permission in this.Permissions)
                {
                    if (Util.CheckLoginUtil.IsHasPermission(permission))
                    {
                        flag = true;
                        break;
                    }
                }
                if (flag == false)
                {
                    if (string.Equals(RedirectType, "json", StringComparison.InvariantCultureIgnoreCase))
                    {
                        System.Web.HttpContext.Current.Response.ContentType = "application/json; charset=utf-8";
                        System.Web.HttpContext.Current.Response.Write(JsonConvert.SerializeObject(new { Code = CodeEnum.PermissionDenied, Message = PermissionMsg }));
                        System.Web.HttpContext.Current.Response.End();
                        filterContext.Result = new EmptyResult();
                    }
                    else
                    {
                        filterContext.Result = controller.RedirectError();
                    }
                }
            }
            base.OnActionExecuting(filterContext);
        }
    }
}