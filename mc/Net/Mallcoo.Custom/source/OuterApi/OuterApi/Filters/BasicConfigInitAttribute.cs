using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace OuterApi.Filters
{
    /// <summary>
    /// 初始化获取基础参数配置
    /// </summary>
    public class BasicConfigInitAttribute : ActionFilterAttribute, IActionFilter
    {
        public override async Task OnActionExecutingAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
        {
            if (actionContext.ControllerContext.Controller is Controllers.BaseApiController)
            {
                var controller = actionContext.ControllerContext.Controller as Controllers.BaseApiController;
                await controller.Init();
            }
            await base.OnActionExecutingAsync(actionContext, cancellationToken);
        }
    }
}