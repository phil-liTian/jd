using Mc.MemberPro.MP.WebSite.Filters;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using Mc.MPUserIdentity.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.MemberPro.MP.WebSite.Core;
using Mallcoo.PMS.Client;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Mallcoo.AspNetCore.MP;

namespace Mc.MemberPro.MP.WebSite.Controllers
{
    [CheckLogin]
    [Basic]
    [CheckMaint("YYSCPayingmember")]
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
        public CMSUserSModel CurrentUser { get; set; }

        public IdentityContext Identity { get; set; }


        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;

            #region 全局过滤AntiXss
            ////判断MVC的方法或控制器是否关闭XSS验证，如果关闭XSS验证则需要进行入参AntiXss过滤
            //if (filterContext.ActionDescriptor.GetCustomAttributes(typeof(ValidateInputAttribute), true).Any() || filterContext.ActionDescriptor.ControllerDescriptor.GetCustomAttributes(typeof(ValidateInputAttribute), true).Any())
            //{
            //    Dictionary<string, string> paraDic = new Dictionary<string, string>();
            //    foreach (var item in filterContext.ActionParameters)
            //    {
            //        if (item.Value is System.String)
            //        {
            //            paraDic.Add(item.Key, (string.IsNullOrEmpty(item.Value as string) ? string.Empty : HttpUtility.HtmlDecode(Microsoft.Security.Application.AntiXss.GetSafeHtmlFragment(HttpUtility.HtmlDecode(HttpUtility.UrlDecode(item.Value as string))))));
            //        }
            //    }
            //    foreach (var item in paraDic)
            //    {
            //        filterContext.ActionParameters.Remove(item.Key);
            //        filterContext.ActionParameters.Add(item.Key, item.Value);
            //    }
            //}
            #endregion

            #region 获取当前页面URL【统一菜单必加代码】

            //获得当前URL的Controller和Action
            string controller = filterContext.RouteData.Values["controller"].ToString().Trim();
            string action = filterContext.RouteData.Values["action"].ToString().Trim();

            ViewBag.currentPagesUrl = string.Format("{0}/{1}", controller, action);

            #endregion

            MallID = request.TryGetValue("mallID") != null ? Convert.ToInt64(request.TryGetValue("mallID", "0").Trim()) : 0;
            ShopID = request.TryGetValue("shopID") != null ? Convert.ToInt64(request.TryGetValue("shopID", "0").Trim()) : 0;
            ViewBag.mallID = MallID;
            ViewBag.shopID = ShopID;
            //付费会员的groupID是5
            ViewBag.groupID = request.TryGetValue("groupID") != null ? Convert.ToInt64(request.TryGetValue("groupID", "0").Trim()) : 5;

            base.OnActionExecuting(filterContext);
        }

        /// <summary>
        /// 异常页面
        /// </summary>
        /// <returns></returns>
        public ActionResult RedirectError(long mallID, int IsGrantedStatus)
        {
            return Redirect(string.Format("{0}Home/AppStoreIntroduce?mallID={1}&status={2}&groupId={3}", WebConfig.SiteDomain, mallID, IsGrantedStatus, ViewBag.groupID));
        }
    }
}