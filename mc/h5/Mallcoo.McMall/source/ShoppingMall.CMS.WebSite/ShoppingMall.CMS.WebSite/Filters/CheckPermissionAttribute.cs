using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Controllers;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShoppingMall.CMS.WebSite.Filters
{
    /// <summary>
    /// 权限判断
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckPermissionAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 普通权限
        /// </summary>
        public PermissionType? Permission { get; set; }

        /// <summary>
        /// 公共商品库权限
        /// </summary>
        public PermissionType? PCLPermission { get; set; }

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
        public CheckPermissionAttribute(PermissionType permission)
        {
            this.Permission = permission;
            Order = 15;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="permission">权限</param>
        /// <param name="pclPermission">公共商品库权限</param>
        public CheckPermissionAttribute(PermissionType permission,PermissionType pclPermission)
        {
            this.Permission = permission;
            this.PCLPermission = pclPermission;
            Order = 15;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="permission">权限</param>
        /// <param name="redirectType"></param>
        public CheckPermissionAttribute(PermissionType permission, string redirectType)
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
            var controller = filterContext.Controller as BaseController;

            PermissionType? _permission = GetPermission(controller.IsPCLUser);

            if (_permission.HasValue && !ShoppingMall.CMS.WebSite.Util.CheckLoginUtil.IsHasPermission(_permission.Value))
            {
                PermissionMsg = !string.IsNullOrEmpty(PermissionMsg) ? PermissionMsg : "登录超时或没有此权限！";


                //PermissionMsg = !string.IsNullOrEmpty(PermissionMsg) ? PermissionMsg : "登录超时或没有此权限！";
                if (string.Equals(RedirectType, "json", StringComparison.InvariantCultureIgnoreCase))
                {
                    System.Web.HttpContext.Current.Response.ContentType = "application/json; charset=utf-8";
                    System.Web.HttpContext.Current.Response.Write(JsonConvert.SerializeObject(new { Code = CodeEnum.PermissionDenied, Message = PermissionMsg }));
                    System.Web.HttpContext.Current.Response.End();
                    filterContext.Result = new EmptyResult();
                }
                else
                {
                    //RedirectUrl = !string.IsNullOrEmpty(RedirectUrl) ? RedirectUrl : "/login";
                    //Mallcoo.Web.CMSv2.Util.CommonBLL.GotoError(1, PermissionMsg);

                    filterContext.Result = controller.RedirectError();
                }

            }

            base.OnActionExecuting(filterContext);
        }

        /// <summary>
        /// 获取配置的权限点
        /// </summary>
        /// <param name="isPCL">当前是否为公共商品库进入</param>
        /// <returns></returns>
        private PermissionType? GetPermission(bool isPCL)
        {
            PermissionType? _permission = Permission;

            if (isPCL && PCLPermission.HasValue)
            {
                _permission = PCLPermission;
            }

            return _permission;
        }

    }
}