using Mallcoo.Pos.MP.ContractModel;
using Mc.Content.Code;
using Mc.Content.Entity.Sales;
using Mc.Content.MG.ClientApp.WebSite.Filters;
using Mc.Content.MG.ClientApp.WebSite.Util;
using Mc.Mall.Enum;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using Mc.MPUserIdentity.ContractModel;
using Mc.MPUserIdentity.Enum;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;
using Ganss.Xss;

namespace Mc.Content.MG.ClientApp.WebSite.Controllers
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

        protected virtual ActionResult GotoPage(string msg, string url = "")
        {
            return Redirect("/Home/Error?mallId=" + Identity.MallID + "&msg=" + msg + "&url" + url);
        }

   
        /// <summary>
        /// 用户身份信息
        /// </summary>
        public IdentityContext Identity { get; set; }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;
            // 检查控制器或动作方法是否有禁用请求大小限制的特性
            var hasDisableRequestSizeLimitAttribute = filterContext.ActionDescriptor.EndpointMetadata.OfType<DisableRequestSizeLimitAttribute>().Any();

            if (hasDisableRequestSizeLimitAttribute)
            {
                var sanitizer = new HtmlSanitizer();
                var paraDic = new Dictionary<string, string>();
                foreach (var item in filterContext.ActionArguments)
                {
                    if (item.Value is string)
                    {
                        var decodedValue = WebUtility.HtmlDecode(Uri.UnescapeDataString(item.Value as string));
                        var safeHtmlFragment = sanitizer.Sanitize(decodedValue);
                        paraDic.Add(item.Key, string.IsNullOrEmpty(safeHtmlFragment) ? string.Empty : WebUtility.HtmlDecode(safeHtmlFragment));
                    }
                }

                foreach (var item in paraDic)
                {
                    filterContext.ActionArguments[item.Key] = item.Value;
                }
            }
        }


    }
}