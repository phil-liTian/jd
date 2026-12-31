using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using WuYue.BI.Api.Config;
using WuYue.BI.Api.Controllers;

namespace WuYue.BI.Api.Filter
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class BiConfigAttribute : ActionFilterAttribute, IActionFilter
    {
        private static char[] split = new[] { ',' };

        /// <summary>
        /// 构造函数
        /// </summary>
        public BiConfigAttribute()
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

                if (reqModel == null && actionContext.Request.Content != null)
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

            //由单独的Cors过滤器控制跨域请求
            //if (actionExecutedContext.Response != null
            //    && actionExecutedContext.Response.Headers != null)
            //{
            //    //携带cookie跨域
            //    actionExecutedContext.Response.Headers.Add("Access-Control-Allow-Credentials", "true");
            //    actionExecutedContext.Response.Headers.Add("Access-Control-Allow-Origin", actionExecutedContext.Request.RequestUri.Scheme + "://localhost:8080");
            //    //actionExecutedContext.Response.Headers.Add("Access-Control-Allow-Origin", "*");
            //    actionExecutedContext.Response.Headers.Add("Access-Control-Allow-Headers", "Content-Type,Accept");
            //    actionExecutedContext.Response.Headers.Add("Access-Control-Allow-Methods", "GET,PUT,POST,DELETE,OPTIONS");
            //}

            return base.OnActionExecutedAsync(actionExecutedContext, cancellationToken);
        }
    }
}