using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Extensions.Primitives;

namespace Mc.MPUserIdentity.AuthService.Client.Mvc
{
    internal static class HttpContextExtension
    {
        /// <summary>
        /// Determines whether the specified HTTP request is an AJAX request.
        /// </summary>
        /// 
        /// <returns>
        /// true if the specified HTTP request is an AJAX request; otherwise, false.
        /// </returns>
        /// <param name="request">The HTTP request.</param><exception cref="T:System.ArgumentNullException">The <paramref name="request"/> parameter is null (Nothing in Visual Basic).</exception>
        internal static bool IsAjaxRequest(this HttpRequest request)
        {
            if (request == null)
                return false;

            if (request.Headers != null)
                return request.Headers["X-Requested-With"] == "XMLHttpRequest";
            return false;
        }

        /// <summary>
        /// 获取query参数
        /// </summary>
        /// <param name="query"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        internal static string TryGetValue(this IQueryCollection query, string key)
        {
            string str = string.Empty;
            if (query != null)
            {
                StringValues value;
                if (query.TryGetValue(key, out value))
                {
                    str = value.ToString();
                }
            }
            return str;
        }

        /// <summary>
        /// 确定是否为此成员定义指定特性类型的一个或多个实例。
        /// </summary>
        /// <param name="attributeType">自定义特性的类型</param>
        /// <param name="inherit">要查找继承的自定义特性的层次结构链，则为 true；否则为 false。</param>
        /// <returns>如果为此成员定义了 attributeType，则为 true；否则为 false。</returns>
        internal static bool IsDefined(this HttpContext context, Type attributeType, bool inherit = true)
        {
            var endpoint = context.Features.Get<IEndpointFeature>()?.Endpoint;
            if (endpoint == null)
            {
                return false;
            }
            var methodinfo = endpoint.Metadata.GetMetadata<ControllerActionDescriptor>()?.MethodInfo;
            if (methodinfo == null)
            {
                return false;
            }
            return methodinfo.IsDefined(attributeType, inherit);
        }
    }
}
