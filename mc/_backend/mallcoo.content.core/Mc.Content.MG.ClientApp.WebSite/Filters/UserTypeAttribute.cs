using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.MG.ClientApp.WebSite.Controllers;
using Mc.Content.MG.ClientApp.WebSite.Util;
using Mc.MPUserIdentity.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.Content.MG.ClientApp.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class UserTypeAttribute : ActionFilterAttribute
    {
        public CMSUserType IdentityType { get; set; }

        public UserTypeAttribute(CMSUserType t) : base()
        {
            IdentityType = t;
        }

        public UserTypeAttribute()
        {

        }



        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            try
            {
                var userInfo = CheckLoginUtil.GetLoginUser();
                if (userInfo == null)
                {
                    GetLoginRedirect(filterContext, WebConfig.SiteDomain_Login, null, WebConfig.SiteDomain_Current);
                    return;
                }
                //判断商户/商场是否被禁用
                //if (userInfo.IdentityType==CMSUserType.ShopUser || userInfo.IdentityType == CMSUserType.MallUser)
                //{
                //    long shopId = userInfo.ShopIDList.First();
                //    var req = new GetSalesDataWhere();
                //    req.ShopId = shopId;
                //    var d = Task.Run(() => Mc.Content.Client.APIClient.GetInstance.GetShopById(req)).Result;
                //    if (d.Code != 1 || d.Data.Status != 1)
                //    {
                //        System.Web.HttpContext.Current.Response.Write("你的账户已经被冻结或删除 ");   //(new { success = false, e = PermissionMsg }));
                //        System.Web.HttpContext.Current.Response.End();
                //    }
                //}

                //判断是商户还是商场用户， 没考虑集团和连锁商户
                if (userInfo.IdentityType != IdentityType)
                {
                    if (filterContext.HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    {
                        filterContext.Result = new JsonResult(new { success = false, e = "您没有访问页面的权限" })
                        {
                            ContentType = "application/json; charset=utf-8"
                        };

                    }
                    else
                    {
                        filterContext.Result = new ContentResult
                        {
                            Content = "您没有访问页面的权限",
                            ContentType = "text/html; charset=utf-8",
                        };
                    }
                    return;
                }
                base.OnActionExecuting(filterContext);
            }
            catch (Exception ex)
            {
                //WebConfig.SiteDomain_Login, WebConfig.SiteDomain_Current, callbackUrl
                GetLoginRedirect(filterContext, WebConfig.SiteDomain_Login,null, WebConfig.SiteDomain_Current);
            }
          
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="filterContext"></param>
        /// <param name="LogingUrl"></param>
        /// <param name="CallbackUrl"></param>
        /// <param name="CurrentDomain"></param>
        /// <returns></returns>
        private RedirectResult GetLoginRedirect(ActionExecutingContext filterContext, string LogingUrl ,string CallbackUrl,string CurrentDomain)
        {
            string currCallbackUrl = null;
            //回调地址
            if (string.IsNullOrWhiteSpace(CallbackUrl))
            {
                
                currCallbackUrl = CurrentDomain + (filterContext.HttpContext.Request.Path+filterContext.HttpContext.Request.QueryString).Substring(1);
            }
            else
            {
                currCallbackUrl = CallbackUrl;
            }

            var paramDict = new Dictionary<string, string>
            {
                {"callbackUrl", HttpUtility.UrlEncode(currCallbackUrl) }
            };

            var urldress = Util.CommonBLL.AddUrlParams(LogingUrl, paramDict);

            return new RedirectResult(urldress);
        }

    }
}