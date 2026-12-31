using OuterApi.Exceptions;
using OuterApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace OuterApi.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class OuterAPISignAuthAttribute : System.Web.Http.Filters.ActionFilterAttribute, IActionFilter
    {
        public bool SignResponse { get; set; }
        public OuterAPISignAuthAttribute(bool signResponse = true)
        {
            SignResponse = signResponse;
        }

        public override async Task OnActionExecutingAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
        {

            if (actionContext.ControllerContext.Controller is Controllers.BaseOuterAPIController)
            {
                var controller = actionContext.ControllerContext.Controller as Controllers.BaseOuterAPIController;
                RequestModelWithSign reqModel = null;
                if (actionContext.ActionArguments.Count > 0)
                {
                    actionContext.ActionArguments["AppID"] = "";
                    actionContext.ActionArguments["AppSecret"] = "";
                    var actionArguments = actionContext.ActionArguments.Values.ToList();
                    foreach (var dicValue in actionArguments)
                    {
                        reqModel = dicValue as RequestModelWithSign;
                        if (reqModel != null)
                        {
                            break;
                        }
                    }
                }

                if (reqModel == null && actionContext.Request.Content != null)
                {
                    reqModel = await actionContext.Request.Content.ReadAsAsync<RequestModelWithSign>(WebApiConfig.MediaTypeFormatters);
                    if (reqModel != null)
                    {
                        actionContext.ActionArguments.Add(Guid.NewGuid().ToString("N"), reqModel);
                    }
                }

                //参数url解码
                reqModel.UrlDecodeElement();

                var appSecret = controller.GetAppSecret(reqModel.AppID);

                //app信息错误时，返回签名异常
                if (string.IsNullOrEmpty(appSecret))
                {
                    throw new OuterAPISignAuthException();
                }

                actionContext.ActionArguments["AppID"] = reqModel.AppID;
                actionContext.ActionArguments["AppSecret"] = appSecret;

                if (false == reqModel.CheckSign(appSecret))
                {
                    throw new OuterAPISignAuthException();
                }

                if (false == reqModel.ParamValid())
                {
                    throw new OuterAPIParamException();
                }
            }

            await base.OnActionExecutingAsync(actionContext, cancellationToken);
        }

        public override async Task OnActionExecutedAsync(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken)
        {
            if (actionExecutedContext.ActionContext.ControllerContext.Controller is Controllers.BaseOuterAPIController)
            {
                if (true == SignResponse)
                {
                    var controller = actionExecutedContext.ActionContext.ControllerContext.Controller as Controllers.BaseOuterAPIController;

                    var responseContent = actionExecutedContext.Response.Content as ObjectContent;
                    var response = responseContent.Value as IAPISign;
                    var appSecret = actionExecutedContext.ActionContext.ActionArguments["AppSecret"].ToString();
                    response.Signature(appSecret);
                }
            }
            await base.OnActionExecutedAsync(actionExecutedContext, cancellationToken);
        }
    }
}