using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Primitives;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace Mc.ClientUser.API.HostCore.Util
{
    public static class ext
    {
        public static bool HasMarkerAttribute<T>(this ActionExecutingContext context)
        {
            if (context.Filters?.Any((IFilterMetadata x) => x.GetType() == typeof(T)) ?? false)
            {
                return true;
            }

            object[] customAttributes = context.Controller.GetType().GetCustomAttributes(typeof(T), inherit: true);
            if (customAttributes != null && customAttributes.Length != 0)
            {
                return true;
            }

            object[] customAttributes2 = context.ActionArguments.GetType().GetCustomAttributes(typeof(T), inherit: true);
            return customAttributes2 != null && customAttributes2.Length != 0;
        }

        public static string TryGetValue(this HttpRequest request, string key, string defaultVal = "")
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

        //
        // 摘要:
        //     Determines whether the specified HTTP request is an AJAX request.
        //
        // 参数:
        //   request:
        //     The HTTP request.
        //
        // 返回结果:
        //     true if the specified HTTP request is an AJAX request; otherwise, false.
        //
        // 异常:
        //   T:System.ArgumentNullException:
        //     The request parameter is null (Nothing in Visual Basic).
        internal static bool IsAjaxRequest(this HttpRequest request)
        {
            if (request?.Headers != null)
            {
                return request.Headers["X-Requested-With"] == "XMLHttpRequest";
            }

            return false;
        }

        //
        // 摘要:
        //     获取query参数
        //
        // 参数:
        //   query:
        //
        //   key:
        public static string TryGetValue(this IQueryCollection query, string key)
        {
            string result = string.Empty;
            if (query == null)
            {
                return result;
            }

            if (query.TryGetValue(key, out var value))
            {
                result = value.ToString();
            }

            return result;
        }

        //
        // 摘要:
        //     确定是否为此成员定义指定特性类型的一个或多个实例。
        //
        // 参数:
        //   attributeType:
        //     自定义特性的类型
        //
        //   inherit:
        //     要查找继承的自定义特性的层次结构链，则为 true；否则为 false。
        //
        // 返回结果:
        //     如果为此成员定义了 attributeType，则为 true；否则为 false。
        internal static bool IsDefined(this HttpContext context, Type attributeType, bool inherit = true)
        {
            Endpoint endpoint = context.Features.Get<IEndpointFeature>()?.Endpoint;
            if (endpoint == null)
            {
                return false;
            }

            MethodInfo methodInfo = endpoint.Metadata.GetMetadata<ControllerActionDescriptor>()?.MethodInfo;
            return methodInfo != null && methodInfo.IsDefined(attributeType, inherit);
        }
    }
}