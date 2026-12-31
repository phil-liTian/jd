using Mc.Park.MP.WebSite.Filters;
using Newtonsoft.Json;
using System.Web;
using Mc.Park.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Nest;
using Microsoft.AspNetCore.Mvc.Controllers;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using Microsoft.AspNetCore.Authorization;

namespace Mc.Park.MP.WebSite.Controllers
{
    [CheckLogin]
    [Basic]
    public class BaseController : Controller, IAuthorize
    {

        /// <summary>
        /// 序列化设置
        /// </summary>
        protected static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        /// <summary>
        /// 用户身份信息
        /// </summary>
        public IdentityContext Identity { get; set; }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;
            #region 全局过滤AntiXss
            var descriptor = (ControllerActionDescriptor)filterContext.ActionDescriptor;
            Dictionary<string, string> paraDic = new Dictionary<string, string>();
            foreach (var item in filterContext.ActionArguments)
            {
                //TODO：这里为屈博支付宝配置页面有两项配置不能使用XSS过滤，所以有啦以下代码
                if (descriptor.ControllerName== "PayConfig" && descriptor.ActionName == "SaveAlipayConfig" && (item.Key == "privatekeywap" || item.Key == "publickeywap"))
                {
                    continue;
                }

                if (item.Value is System.String)
                {
                    paraDic.Add(item.Key, (string.IsNullOrEmpty(item.Value as string) ? string.Empty : HttpUtility.HtmlDecode(item.Value as string))); //Microsoft.Security.Application.AntiXss.GetSafeHtmlFragment(HttpUtility.HtmlDecode(HttpUtility.UrlDecode()))
                }
            }
            foreach (var item in paraDic)
            {
                filterContext.ActionArguments.Remove(item.Key);
                filterContext.ActionArguments.Add(item.Key, item.Value);
            }
            //}
            #endregion

            #region 获取当前页面URL【统一菜单必加代码】

            //获得当前URL的Controller和Action
            string controller = filterContext.RouteData.Values["controller"].ToString();
            string action = filterContext.RouteData.Values["action"].ToString();
            string its = request.Query["__its"];

            ViewBag.currentPagesUrl = string.Format("{0}/{1}", controller, action);
            //处理同一路由不同页面的问题
            if (its != null)
            {
                ViewBag.currentPagesUrl = string.Format("{0}/{1}?__its={2}", controller, action, Convert.ToInt32(its));
            }
            #endregion
        }



        protected string GetPlaceHolder()
        {
            string placeholder = "-t";
            switch (WebConfig.ParkMPEnvironmentType)
            {
                case "1":
                    placeholder = "-p";
                    break;
                case "2":
                    placeholder = "";
                    break;
                default:
                    placeholder = "-t";
                    break;
            }
            return placeholder;
        }
    }
}