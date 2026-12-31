using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Exceptions;
using ShoppingMall.Enum;
using System.Net;

namespace ShoppingMall.CMS.Service.HostWeb.Filters
{
    /// <summary>
    /// 权限判断
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckPermissionAttribute : ActionFilterAttribute, IActionFilter
    {
        /// <summary>
        /// 权限 
        /// </summary>
        public PermissionType? Permission { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string PermissionMsg { get; set; }
        /// <summary>
        /// RedirectType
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
            //this.RedirectType = "json";
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="redirectType">权限</param>
        /// <param name="permission"></param>
        public CheckPermissionAttribute(string redirectType, PermissionType permission)
        {
            this.Permission = permission;
            this.RedirectType = redirectType;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CheckPermissionAttribute()
        {
            //this.RedirectType = "json";
        }

        #endregion

        /// <summary>
        /// OnActionExecuting
        /// </summary>
        /// <param name="actionContext"></param>
        public override void OnActionExecuting(ActionExecutingContext actionContext)
        {
            //在 CustomConfigurationAttribute 中统一获取了，此处再写是多此一举
            //try
            //{
            //    string querystring = actionContext.ControllerContext.Request.RequestUri.Query;
            //    string baseUrl = null;
            //    var dataDict = Common.GetUrlParams(querystring, out baseUrl);
            //    string token = dataDict.GetValue("_token");
            //    Mc.MPUserIdentity.AuthService.Client.HttpContextData.Token = token;
            //}
            //catch { }
            //var response = new HttpResponseMessage(HttpStatusCode.OK);
            if (Permission.HasValue)
            {
                //bool isHasPer = !Core.CheckLoginUtil.IsHasPermission(Permission.Value);
                if (Permission.HasValue && !Core.CheckLoginUtil.IsHasPermission(Permission.Value))
                {
                    PermissionMsg = !string.IsNullOrEmpty(PermissionMsg) ? PermissionMsg : "登录超时或没有此权限！";
                    var ex = new NotHasPermissionException(PermissionMsg, Permission.Value);
                    //response.Content = new StringContent(JsonConvert.SerializeObject(Result.Error(CodeEnum.PermissionDenied, ex.Message)), System.Text.Encoding.UTF8, "application/json");
                    var jsonResponse = new ContentResult
                    {
                        Content = JsonConvert.SerializeObject(Result.Error(CodeEnum.PermissionDenied, ex.Message)),
                        ContentType = "application/json",
                        StatusCode = 200
                    };
                    actionContext.Result = jsonResponse;
                }
            }

            base.OnActionExecuting(actionContext);
        }

    }
}