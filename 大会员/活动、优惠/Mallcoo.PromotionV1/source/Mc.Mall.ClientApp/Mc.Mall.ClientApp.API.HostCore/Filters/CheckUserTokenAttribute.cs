using Mc.Mall.ClientApp.API.HostCore.Exceptions;
using Mc.Mall.ClientApp.API.HostCore.Util;
using Mc.Mall.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace Mc.Mall.ClientApp.API.HostCore.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class CheckUserTokenAttribute : ActionFilterAttribute, IActionFilter
    {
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
                //var token = HttpContextData.GetUserToken(actionContext.Request);
                //var res = await ClientUser.Auth.Client.AuthAPIClient.GetInstance.GetUIDAsync(
                //    new ClientUser.Service.ContractModel.Areas.UserAuth.UserAuthRequest()
                //    {
                //        Header = new Raven.Rpc.IContractModel.Header()
                //        {
                //            Token = token
                //        }
                //    });

                var res = await ClientUser.Auth.CacheClient.UserAuthClient.GetUIDByTokenAsync(controller.UserToken, controller.ProjectType);

                if (res.Data > 0)
                {
                    HttpContextData.SetUID(actionContext.Request, res.Data);
                }
                else
                {
                    throw new UserTokenErrorException();
                }
            }
            await base.OnActionExecutingAsync(actionContext, cancellationToken);
        }

    }
}