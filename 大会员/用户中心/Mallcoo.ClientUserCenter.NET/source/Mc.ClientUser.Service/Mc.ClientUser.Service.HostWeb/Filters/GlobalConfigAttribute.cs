using System.Text.Json;
using System.Web;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.HostWeb.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.ClientUser.Service.HostWeb.Filters
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class GlobalConfigAttribute : ActionFilterAttribute, IActionFilter
    {
        private static char[] split = new[] { ',' };

        /// <summary>
        /// 构造函数
        /// </summary>
        public GlobalConfigAttribute() : base()
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="actionContext"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task OnActionExecutionAsync(ActionExecutingContext actionContext, ActionExecutionDelegate next)
        {
            if (actionContext.Controller is BaseApiController)
            {
                var controller = actionContext.Controller as BaseApiController;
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

                if (reqModel == null && actionContext.HttpContext.Request.HasJsonContentType())
                {
                    reqModel = await actionContext.HttpContext.Request.ReadContentFromBodyAsync<RequestModel>();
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
                            var _temp = HttpUtility.UrlDecode(reqModel.Header.Token).Split(split, StringSplitOptions.RemoveEmptyEntries);
                            controller.UserToken = _temp[0];
                            if (_temp.Length > 1)
                            {
                                controller.ProjectType = Convert.ToInt64(_temp[1]);
                            }
                        }
                    }
                }
            }
            await base.OnActionExecutionAsync(actionContext, next);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="actionExecutedContext"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            if (context.Exception != null)
            {
                context.Result = new OkObjectResult(BaseApiController.Error(context.Exception));
                context.ExceptionHandled=true;
            }
            base.OnActionExecuted(context);
        }
    }
}