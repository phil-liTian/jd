using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Primitives;

namespace Mc.Gift.MP.API.HostWeb.Filters
{
    /// <summary>
    /// 验证MallID
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckMallIDAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public CheckMallIDAttribute()
        {
            Order = 15;
        }

        /// <summary>
        /// OnActionExecuting
        /// </summary>
        /// <param name="filterContext"></param>
        public override async Task OnActionExecutionAsync(ActionExecutingContext filterContext, ActionExecutionDelegate next)
        {
            var request = filterContext.HttpContext.Request;
            string mallId = TryGetValue(request,"MallID");
          
            await base.OnActionExecutionAsync(filterContext, next);
        }

        public static string TryGetValue(HttpRequest request, string key, string defaultVal = "")
        {
            if (request == null || string.IsNullOrWhiteSpace(key))
            {
                return defaultVal;
            }

            string text = defaultVal;
            try
            {
                StringValues? stringValues = request.Query?[key];
                text = (stringValues.HasValue ? ((string)stringValues.GetValueOrDefault()) : null);
                if (!string.IsNullOrWhiteSpace(text))
                {
                    return text ?? defaultVal;
                }

                text = request.RouteValues?[key]?.ToString();
                if (!string.IsNullOrWhiteSpace(text))
                {
                    return text ?? defaultVal;
                }

                stringValues = ((!request.HasFormContentType) ? new StringValues?(defaultVal) : request.Form?[key]);
                text = (stringValues.HasValue ? ((string)stringValues.GetValueOrDefault()) : null);
                if (!string.IsNullOrWhiteSpace(text))
                {
                    return text ?? defaultVal;
                }

                text = request.Cookies?[key];
                if (!string.IsNullOrWhiteSpace(text))
                {
                    return text ?? defaultVal;
                }
            }
            catch
            {
            }

            return text ?? defaultVal;
        }
    }
}
