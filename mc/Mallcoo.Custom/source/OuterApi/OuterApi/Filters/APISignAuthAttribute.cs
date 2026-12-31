using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace OuterApi.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class APISignAuthAttribute : System.Web.Http.Filters.ActionFilterAttribute, IActionFilter
    {
        /// <summary>
        /// 请求签名
        /// </summary>
        public bool RequestAuth { get; set; }
        /// <summary>
        /// 返回签名
        /// </summary>
        public bool ResponseSign { get; set; }

        public APISignAuthAttribute(bool requestAuth = true, bool responseSign = true)
        {
            RequestAuth = requestAuth;
            ResponseSign = responseSign;
        }
        public override Task OnActionExecutingAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
        {
            if (true == RequestAuth)
            {
                //签名验证
            }
            return base.OnActionExecutingAsync(actionContext, cancellationToken);
        }
        public override Task OnActionExecutedAsync(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken)
        {
            if (true == ResponseSign)
            {
                //对返回内容签名
            }
            return base.OnActionExecutedAsync(actionExecutedContext, cancellationToken);
        }
    }
}