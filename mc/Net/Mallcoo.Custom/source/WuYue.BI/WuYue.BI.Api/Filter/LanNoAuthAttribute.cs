using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace WuYue.BI.Api.Filter
{
    /// <summary>
    /// 内网不验证特性
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class LanNoAuthAttribute : ActionFilterAttribute
    {
        public async override Task OnActionExecutingAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
        {
            if (HttpContext.Current.Request.UserHostAddress.Contains("172.16"))
            {
                await base.OnActionExecutingAsync(actionContext, cancellationToken);
            }
            else
            {
                actionContext.Response = actionContext.Request.CreateResponse(new WuYue.BI.ContractModel.ResponseModel
                {
                    Code = -101,
                    Message = "登陆失效"
                });
            }
        }
    }
}