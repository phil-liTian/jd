using Mc.MPUserIdentity.AuthService.Client.Auth;
using Mc.MPUserIdentity.ContractModel;
using Mc.OpenPlatform.MP.WebSite.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Mc.OpenPlatform.MP.WebSite.Core;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Authorization;

namespace Mc.OpenPlatform.MP.WebSite.Controllers
{
    [CheckLogin]
    [Basic]
    public class BaseController : Controller, Mc.MPUserIdentity.AuthService.Client.Auth.IAuthorize
    {
        /// <summary>
        /// 商家ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 当前登录用户
        /// </summary>
        /// <returns></returns>
        public CMSUserSModel currentUser { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public int its { get; set; }

        /// <summary>
        /// 用户身份信息
        /// </summary>
        public IdentityContext Identity { get; set; }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;

            #region 全局过滤AntiXss

            //判断MVC的方法或控制器是否关闭XSS验证，如果关闭XSS验证则需要进行入参AntiXss过滤
            //if (filterContext.ActionDescriptor.EndpointMetadata.OfType<ValidateInputAttribute>().Any() || filterContext.ActionDescriptor.ControllerDescriptor.GetCustomAttributes(typeof(ValidateInputAttribute), true).Any())
            //{
            //    Dictionary<string, string> paraDic = new Dictionary<string, string>();
            //    foreach (var item in filterContext.ActionArguments)
            //    {
            //        if (item.Value is System.String)
            //        {
            //            paraDic.Add(item.Key, (string.IsNullOrEmpty(item.Value as string) ? string.Empty : HttpUtility.HtmlDecode(Microsoft.Security.Application.AntiXss.GetSafeHtmlFragment(HttpUtility.HtmlDecode(HttpUtility.UrlDecode(item.Value as string))))));
            //        }
            //    }
            //    foreach (var item in paraDic)
            //    {
            //        filterContext.ActionArguments.Remove(item.Key);
            //        filterContext.ActionArguments.Add(item.Key, item.Value);
            //    }
            //}

            #endregion

            #region 获取当前页面URL【统一菜单必加代码】

            //获得当前URL的Controller和Action
            string controller = filterContext.RouteData.Values["controller"].ToString().Trim();
            string action = filterContext.RouteData.Values["action"].ToString().Trim();
            string __its = request.Query["__its"];

            ViewBag.currentPagesUrl = string.Format("{0}/{1}", controller, action);
            //处理同一路由不同页面的问题
            if (__its != null)
            {
                its = Convert.ToInt32(__its);
                ViewBag.currentPagesUrl = string.Format("{0}/{1}?__its={2}", controller, action, its);
            }
            else
            {
                __its = request.Query["lotteryType"];
                if (__its != null)
                {
                    its = Convert.ToInt32(__its);
                    ViewBag.currentPagesUrl = string.Format("{0}/{1}?lotteryType={2}", controller, action, its);
                }
            }

            #endregion

            MallID = (string)request.Query["mallID"] != null ? Convert.ToInt64(((string)request.Query["mallID"]).Trim()) : 0;
            ShopID = (string)request.Query["shopID"] != null ? Convert.ToInt64(((string)request.Query["shopID"]).Trim()) : 0;
            ViewBag.mallID = MallID;
            ViewBag.shopID = ShopID;
            ViewBag.its = its;
            ViewBag.groupID = (string)request.Query["groupID"] != null ? Convert.ToInt64(((string)request.Query["groupID"]).Trim()) : 0;
            ViewBag._appID = MallID > 0 ? 5 : 4;

            base.OnActionExecuting(filterContext);
            
        }

    }
}