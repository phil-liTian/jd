using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using System.Net.Http;
using Raven.Rpc.IContractModel;
using Mc.Park.DiscountService.HostCore.Exceptions;
using Mc.Park.DiscountService.HostCore.Controllers;
using Mc.Park.DiscountService.HostCore.Config;

namespace Mc.Park.DiscountService.HostCore.Filter
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class CustomConfigAttribute : ActionFilterAttribute, IActionFilter
    {
        private static char[] split = new[] { ',' };

        /// <summary>
        /// 构造函数
        /// </summary>
        public CustomConfigAttribute()
            : base()
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="actionContext"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task OnActionExecutingAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
        {
            if (actionContext.ControllerContext.Controller is Controllers.BaseApiController)
            {
                var controller = actionContext.ControllerContext.Controller as Controllers.BaseApiController;
                RequestModel reqModel = null;
                if (actionContext.ActionArguments.Count > 0)
                {
                    foreach (var dic in actionContext.ActionArguments)
                    {
                        reqModel = dic.Value as RequestModel;
                        if (reqModel != null)
                        {
                            break;
                        }
                    }
                }

                if (reqModel == null && actionContext.Request.Content != null && actionContext.Request.Content.Headers.ContentLength != null)
                {
                    reqModel = await actionContext.Request.Content.ReadAsAsync<RequestModel>(WebApiConfig.MediaTypeFormatters);
                    if (reqModel != null)
                    {
                        actionContext.ActionArguments.Add(Guid.NewGuid().ToString("N"), reqModel);
                    }
                }

                if (reqModel != null)
                {
                    //controller.ProjectType = reqModel.ProjectType;
                    if (reqModel.Header != null)
                    {
                        if (!string.IsNullOrEmpty(reqModel.Header.Token))
                        {
                            var _temp = reqModel.Header.Token.Split(split, StringSplitOptions.RemoveEmptyEntries);
                            controller.UserToken = _temp[0];
                            //HttpContextData.SetUserToken(actionContext.Request, _temp[0]);
                            if (_temp.Length > 1)
                            {
                                controller.ProjectType = Convert.ToInt64(_temp[1]);
                            }
                        }
                    }
                }
            }
            await base.OnActionExecutingAsync(actionContext, cancellationToken);
        }


        public override Task OnActionExecutedAsync(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken)
        {
            if (actionExecutedContext.Exception != null)
            {
                actionExecutedContext.Response = actionExecutedContext.Request.CreateResponse(BaseApiController.Error(actionExecutedContext.Exception));
            }

            if (actionExecutedContext.Response != null
                && actionExecutedContext.Response.Headers != null)
            {
                actionExecutedContext.Response.Headers.Add("Access-Control-Allow-Origin", "*");
                actionExecutedContext.Response.Headers.Add("Access-Control-Allow-Headers", "Content-Type,Accept");
                actionExecutedContext.Response.Headers.Add("Access-Control-Allow-Methods", "GET,PUT,POST,DELETE,OPTIONS");
            }

            return base.OnActionExecutedAsync(actionExecutedContext, cancellationToken);
        }
    }
}