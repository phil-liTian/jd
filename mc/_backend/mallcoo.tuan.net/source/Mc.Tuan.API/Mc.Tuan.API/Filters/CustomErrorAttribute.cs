using Mc.Tuan.API.Controllers;
using Mc.Tuan.API.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http.Filters;
using System.Threading;
using System.Web.Http.Controllers;

namespace Mc.Tuan.API.Filters
{
    [AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    public class CustomErrorAttribute : ActionFilterAttribute, IActionFilter
    {
#if _diag
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            long sTime = Tuan.Util.Common.ConvertDateTimeLong(DateTime.Now);
            base.OnActionExecuting(actionContext);
            long eTime = Tuan.Util.Common.ConvertDateTimeLong(DateTime.Now);
            actionContext.Request.Headers.Add("custom_executing_uTime", (eTime - sTime).ToString());
        }
#endif
        public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
        {
#if _diag
            long sTime = Tuan.Util.Common.ConvertDateTimeLong(DateTime.Now);
#endif
            if (actionExecutedContext.Exception != null)
            {
                if (actionExecutedContext.Exception is UserTokenErrorException)
                {
                    actionExecutedContext.Response = actionExecutedContext.Request.CreateResponse(BaseApiController.UserTokenError());
                    actionExecutedContext.Exception = null;
                }
            }
            base.OnActionExecuted(actionExecutedContext);
#if _diag
            long executingUsedTime = long.Parse(actionExecutedContext.Request.Headers.GetValues("custom_executing_uTime").First());
            long eTime = Tuan.Util.Common.ConvertDateTimeLong(DateTime.Now);
            long used = eTime - sTime;
            if (actionExecutedContext.Response != null)
                actionExecutedContext.Response.Headers.Add("custom_uTime", string.Format("executing used:{0}, executed used:{1}", executingUsedTime, used));
#endif
        }
    }
}
