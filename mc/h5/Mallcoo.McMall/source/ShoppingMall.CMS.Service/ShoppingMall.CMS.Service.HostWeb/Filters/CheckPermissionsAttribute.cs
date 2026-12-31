using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using System.Web.Http.Filters;
using ShoppingMall.CMS.Service.HostWeb.Core;
using ShoppingMall.ClientApp.Service.HostWeb.Exceptions;
using ShoppingMall.Enum;
using ShoppingMall.CMS.Service.HostWeb.Controllers;
using ShoppingMall.Web.Util;
using ShoppingMall.CMS.BusinessModel;
using System.Net.Http;
using System.Net;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;

namespace ShoppingMall.CMS.Service.HostWeb.Filters
{
    /// <summary>
    /// 权限判断
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckPermissionsAttribute : ActionFilterAttribute, IActionFilter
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

        #region 构造函数

  
     
        /// <summary>
        /// 
        /// </summary>
        /// <param name="permissions"></param>
        public CheckPermissionsAttribute(params PermissionType[] permissions)
        {
            this.Permissions = permissions;
            //this.RedirectType = "json";
        }

      
        /// <summary>
        /// 
        /// </summary>
        /// <param name="redirectType"></param>
        /// <param name="permissions"></param>
        public CheckPermissionsAttribute(string redirectType, params PermissionType[] permissions)
        {
            this.Permissions = permissions;
            this.RedirectType = redirectType;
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
        public override void OnActionExecuting(System.Web.Http.Controllers.HttpActionContext actionContext)
        {
            try
            {
                string querystring = actionContext.ControllerContext.Request.RequestUri.Query;
                string baseUrl = null;
                var dataDict = Common.GetUrlParams(querystring, out baseUrl);
                string token = dataDict.GetValue("_token");

                //WebSiteCommon.SetToken(token);
                //WebSiteCommon.SetDefaultParams(token);
                Mc.MPUserIdentity.AuthService.Client.HttpContextData.Token = token;
            }
            catch { }
            if (this.Permissions != null && this.Permissions.Length > 0)
            {
                var flag = false;
                NotHasPermissionException ex = null;
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                foreach (var permission in this.Permissions)
                {
                    if (Core.CheckLoginUtil.IsHasPermission(permission))
                    {
                        flag = true;
                        break;
                    }
                    else
                    {
                        if (ex == null)
                        {
                            PermissionMsg = !string.IsNullOrEmpty(PermissionMsg) ? PermissionMsg : "抱歉，您暂无操作权限！";
                            ex = new NotHasPermissionException(PermissionMsg, permission);
                          
                        }
                    }
                }
                if (flag == false)
                {
                    response.Content = new StringContent(JsonConvert.SerializeObject(Result.Error(CodeEnum.PermissionDenied, ex.Message)), System.Text.Encoding.UTF8, "application/json");
                    actionContext.Response = response;
                }
            }
            base.OnActionExecuting(actionContext);
        }
    }
}