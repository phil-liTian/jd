using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util
{
    public static class HttpRequestExtensions
    {
        private const string XmlHttpRequest = "XMLHttpRequest";

        public static bool IsAjaxRequest(this HttpRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            return request.Headers["X-Requested-With"] == XmlHttpRequest;
        }


        public static bool IsDefined(this HttpContext context, Type attributeType)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            if (attributeType == null)
            {
                throw new ArgumentNullException(nameof(attributeType));
            }

            var endpoint = context.GetEndpoint();
            if (endpoint == null)
            {
                return false;
            }

            var descriptor = endpoint.Metadata.GetMetadata<ControllerActionDescriptor>();
            if (descriptor == null)
            {
                return false;
            }

            // 检查控制器是否定义了该属性
            if (descriptor.ControllerTypeInfo.GetCustomAttributes(attributeType, true).Any())
            {
                return true;
            }

            // 检查操作方法是否定义了该属性
            if (descriptor.MethodInfo.GetCustomAttributes(attributeType, true).Any())
            {
                return true;
            }

            return false;
        }
    }
}
