using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Exceptions;
using ShoppingMall.Enum;
using ShoppingMall.Web.Util;
using System.Net;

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
            this.Permissions = GeneralPermissions;
        }

        /// <summary>
        /// 针对接口，使用的地方很多，给出基本的权限点
        /// </summary>
        private static readonly PermissionType[] GeneralPermissions = new PermissionType[] {
            PermissionType.MallProductList,
            PermissionType.ProductList,
            PermissionType.MallProductCheck,
            PermissionType.OrderList,
            PermissionType.OrderMallList,
            PermissionType.PCL_OrderList,
            PermissionType.ReturnOrderList,
            PermissionType.PCL_ReturnOrderList,
            PermissionType.PCL_ProductList,
            PermissionType.GroupOrder,
            PermissionType.GroupFreight,
            PermissionType.GroupProduct,
            PermissionType.GroupBaseConfig
        };

        #endregion

        /// <summary>
        /// OnActionExecuting
        /// </summary>
        /// <param name="actionContext"></param>
        public override void OnActionExecuting(ActionExecutingContext actionContext)
        {
            try
            {
                string querystring = actionContext.HttpContext.Request.QueryString.Value??"";
                string baseUrl = null;
                var dataDict = ShoppingMall.Web.Util.Common.GetUrlParams(querystring, out baseUrl);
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