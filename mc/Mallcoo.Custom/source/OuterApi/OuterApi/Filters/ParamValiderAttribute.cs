using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using OuterApi.Exceptions;
using OuterApi.Models;

namespace OuterApi.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class ParamValiderAttribute : System.Web.Http.Filters.ActionFilterAttribute, IActionFilter
    {
        public override async Task OnActionExecutingAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
        {
            var controller = actionContext.ControllerContext.Controller as Controllers.BaseApiController;
            RequestModel reqModel = null;
            if (actionContext.ActionArguments.Count > 0)
            {
                var actionArguments = actionContext.ActionArguments.Values.ToList();
                foreach (var dicValue in actionArguments)
                {
                    reqModel = dicValue as RequestModel;
                    if (reqModel != null)
                    {
                        break;
                    }
                }
            }
            //if (reqModel == null && actionContext.Request.Content != null)
            //{
            //    reqModel = await actionContext.Request.Content.ReadAsAsync<RequestModel>(WebApiConfig.MediaTypeFormatters);
            //    if (reqModel != null)
            //    {
            //        actionContext.ActionArguments.Add(Guid.NewGuid().ToString("N"), reqModel);
            //    }
            //}
            if (reqModel == null)
            {
                throw new ParamErrorException();
            }
            if (reqModel.ParamValid() == false)
            {
                throw new ParamErrorException();
            }

            await base.OnActionExecutingAsync(actionContext, cancellationToken);
        }
    }
}