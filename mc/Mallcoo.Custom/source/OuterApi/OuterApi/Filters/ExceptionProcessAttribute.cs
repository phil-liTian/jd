using OuterApi.Controllers;
using OuterApi.Controllers.Interface;
using OuterApi.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Filters;

namespace OuterApi.Filters
{
    [AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    public class ExceptionProcessAttribute : ActionFilterAttribute, IActionFilter
    {
        public override Task OnActionExecutedAsync(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken)
        {
            if (actionExecutedContext.Exception != null)
            {
                if (actionExecutedContext.Exception is ParamErrorException)
                {
                    actionExecutedContext.Exception = null;
                    actionExecutedContext.Response = actionExecutedContext.Request.CreateResponse((actionExecutedContext.ActionContext.ControllerContext.Controller as BaseApiController).ParamError());
                }
                else if (actionExecutedContext.Exception is SignAuthException)
                {
                    actionExecutedContext.Exception = null;
                    actionExecutedContext.Response = actionExecutedContext.Request.CreateResponse((actionExecutedContext.ActionContext.ControllerContext.Controller as IBaseSignApiController).SignAuthError());
                }
                else if (actionExecutedContext.Exception is OuterAPIParamException)
                {
                    actionExecutedContext.Exception = null;
                    actionExecutedContext.Response = actionExecutedContext.Request.CreateResponse((actionExecutedContext.ActionContext.ControllerContext.Controller as BaseOuterAPIController).ParamError());
                }
                else if (actionExecutedContext.Exception is OuterAPISignAuthException)
                {
                    actionExecutedContext.Exception = null;
                    actionExecutedContext.Response = actionExecutedContext.Request.CreateResponse((actionExecutedContext.ActionContext.ControllerContext.Controller as BaseOuterAPIController).SignAuthError());
                }
                else if (actionExecutedContext.Exception is NotConfiguredException)
                {
                    actionExecutedContext.Exception = null;
                    actionExecutedContext.Response = actionExecutedContext.Request.CreateResponse((actionExecutedContext.ActionContext.ControllerContext.Controller as IMallExConfigController).MallExConfigError());
                }
            }
            return base.OnActionExecutedAsync(actionExecutedContext, cancellationToken);
        }
    }
}