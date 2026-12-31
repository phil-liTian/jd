using Mc.ClientUser.Auth.CacheClient;
using Mc.Mobile.API.Util;
using Mc.Mobile.API.Util.Exceptions;
using Mc.Park.ClientApp.WebApi.Exceptions;
using Microsoft.AspNetCore.Mvc.Filters;
using Raven.Rpc.IContractModel;


namespace Mc.Park.ClientApp.WebApi.Filter
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class CheckUserTokenAttribute : ActionFilterAttribute, IActionFilter, IFilterMetadata
    {
        public bool IsThrowException { get; set; }

        public CheckUserTokenAttribute()
        {
            IsThrowException = true;
        }

        public CheckUserTokenAttribute(bool isThrowException)
        {
            IsThrowException = isThrowException;
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext actionContext, ActionExecutionDelegate cancellationToken)
        {
            if (actionContext.Controller is Controllers.BaseApiController)
            {
                UserAuthClient userAuthClient = actionContext.HttpContext.RequestServices.GetService<UserAuthClient>();
                var controller = actionContext.Controller as Controllers.BaseApiController;
                ResponseModel<long, int> res = new ResponseModel<long, int>();

                if (!string.IsNullOrEmpty(controller.UserToken) && userAuthClient != null)
                {
                    res = controller.UserToken.IndexOf(',') > -1 
                        ? await userAuthClient.GetUIDByTokenAsync(controller.UserToken, controller.ProjectType) 
                        : await userAuthClient.GetUIDByTokenAsync(controller.UserToken);
                    if (res.Data > 0)
                    {
                        HttpContextDataHelper.SetUID(actionContext.HttpContext, res.Data);
                    }
                    else
                    {
                        if (IsThrowException /*|| res.Code == 320*/)
                            throw new UserTokenErrorException();
                        else
                            HttpContextDataHelper.SetUID(actionContext.HttpContext, 0);
                    }
                }
                else
                {
                    if (IsThrowException)
                        throw new UserTokenErrorException();
                    else
                        HttpContextDataHelper.SetUID(actionContext.HttpContext, 0);
                }
            }
            await base.OnActionExecutionAsync(actionContext, cancellationToken);
        }
    }
}