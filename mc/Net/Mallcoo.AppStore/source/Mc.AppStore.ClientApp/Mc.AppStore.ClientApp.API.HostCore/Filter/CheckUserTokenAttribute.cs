using Mc.AppStore.ClientApp.API.HostCore.Exceptions;
using Mc.AppStore.ClientApp.API.HostCore.Util;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace Mc.AppStore.ClientApp.API.HostCore.Filter
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class CheckUserTokenAttribute : ActionFilterAttribute, IActionFilter
    {
        public bool IsThrowException { get; set; }

        public CheckUserTokenAttribute()
        {
            IsThrowException = true;
        }

        public CheckUserTokenAttribute(bool isThrowException)
        {
            IsThrowException = IsThrowException;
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
                ResponseModel<long, int> res = new ResponseModel<long, int>();

                if (!string.IsNullOrEmpty(controller.UserToken))
                {
                    res = controller.UserToken.IndexOf(',') > -1 
                        ? await ClientUser.Auth.CacheClient.UserAuthClient.GetUIDByTokenAsync(controller.UserToken, controller.ProjectType) 
                        : await ClientUser.Auth.CacheClient.UserAuthClient.GetUIDByTokenAsync(controller.UserToken);
                    if (res.Data > 0)
                    {
                        HttpContextData.SetUID(actionContext.Request, res.Data);
                    }
                    else
                    {
                        if (IsThrowException /*|| res.Code == 320*/)
                            throw new UserTokenErrorException();
                        else
                            HttpContextData.SetUID(actionContext.Request, 0);
                    }
                }
                else
                {
                    if (IsThrowException)
                        throw new UserTokenErrorException();
                    else
                        HttpContextData.SetUID(actionContext.Request, 0);
                }
            }
            await base.OnActionExecutingAsync(actionContext, cancellationToken);
        }
    }
}