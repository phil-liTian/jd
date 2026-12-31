using System;
using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.OpenPlatform.Tests.APITest.WebSite.Core
{
    /// <summary>
    /// 跨域来源限制：仅允许 *.mallcoo.cn 域名调用。
    /// 取请求的 Origin（缺失时回退到 Referer）的 Host 进行校验，
    /// 域名为 mallcoo.cn 或以 .mallcoo.cn 结尾才放行，否则返回 403。
    /// </summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
    public class AllowMallcooOriginAttribute : ActionFilterAttribute
    {
        private const string AllowedSuffix = ".mallcoo.cn";
        private const string AllowedRoot = "mallcoo.cn";

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var request = context.HttpContext.Request;
            var origin = request.Headers["Origin"].ToString();
            var referer = request.Headers["Referer"].ToString();

            // 优先用 Origin 判断，没有 Origin 时回退到 Referer
            var sourceUri = !string.IsNullOrWhiteSpace(origin) ? origin
                          : (!string.IsNullOrWhiteSpace(referer) ? referer : null);

            // 非浏览器请求（Origin/Referer 均缺失）不涉及跨域，放行
            if (string.IsNullOrWhiteSpace(sourceUri))
            {
                return;
            }

            if (!IsAllowedOrigin(sourceUri))
            {
                context.Result = new ContentResult
                {
                    StatusCode = (int)HttpStatusCode.Forbidden,
                    Content = "{\"success\":false,\"mess\":\"非法来源调用\"}",
                    ContentType = "application/json; charset=utf-8"
                };
                return;
            }

            // 放行时回写 CORS 头，允许 *.mallcoo.cn 跨域调用
            var response = context.HttpContext.Response;
            response.Headers["Access-Control-Allow-Origin"] = origin;
            response.Headers["Access-Control-Allow-Methods"] = "GET,POST";
            response.Headers["Access-Control-Allow-Headers"] = "*";

            base.OnActionExecuting(context);
        }

        /// <summary>
        /// 判断来源 Host 是否属于 *.mallcoo.cn
        /// </summary>
        private static bool IsAllowedOrigin(string source)
        {
            try
            {
                var uri = new Uri(source);
                var host = uri.Host;
                if (string.IsNullOrEmpty(host))
                {
                    return false;
                }
                host = host.TrimEnd('.').ToLowerInvariant();
                return host == AllowedRoot || host.EndsWith(AllowedSuffix);
            }
            catch
            {
                return false;
            }
        }
    }
}
