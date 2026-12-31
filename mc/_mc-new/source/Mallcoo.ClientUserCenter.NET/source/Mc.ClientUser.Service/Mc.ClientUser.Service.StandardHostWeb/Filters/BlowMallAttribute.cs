using Mc.ClientUser.Cache;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.HostCore.Exceptions;
using Mc.ClientUser.Service.StandardHostWeb;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.ClientUser.Service.HostCore.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class BlowMallAttribute : ActionFilterAttribute, IActionFilter
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public BlowMallAttribute() : base()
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
            if (actionContext.Controller is Controllers.BaseApiController)
            {
                var controller = actionContext.Controller as Controllers.BaseApiController;
                BlowMallRequest reqModel = null;
                if (actionContext.ActionArguments.Count > 0)
                {
                    foreach (var dic in actionContext.ActionArguments)
                    {
                        //reqModel = ModelConverter.ConvertObject<Object, BlowMallRequest>(dic.Value);
                        reqModel =Newtonsoft.Json.JsonConvert.DeserializeObject<BlowMallRequest>(Newtonsoft.Json.JsonConvert.SerializeObject(dic.Value));
                        if (reqModel != null)
                        {
                            break;
                        }
                    }
                }

                if (reqModel == null && actionContext.HttpContext.Request.HasJsonContentType())
                {
                    reqModel = await actionContext.HttpContext.Request.ReadContentFromBodyAsync<BlowMallRequest>();
                    if (reqModel != null)
                    {
                        actionContext.ActionArguments.Add(Guid.NewGuid().ToString("N"), reqModel);
                    }
                }

                if (reqModel != null && reqModel.MallID!=0)
                {
                    if (await BlowMallCache.Instance.BlowMallExists(reqModel.MallID))
                    {
                        throw new BlowMallError();
                    }
                }
            }
            await base.OnActionExecutionAsync(actionContext, next);
        }
    }
}
