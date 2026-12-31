using Mc.ClientUser.MP.HostApi.Util;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;

namespace Mc.ClientUser.MP.HostApi.Filters
{
    public class MPCustomExceptionAttribute : ExceptionFilterAttribute
    {
        public override async Task OnExceptionAsync(ExceptionContext filterContext)
        {
            // TODO: 异常
            //if (filterContext.Exception is System.Web.HttpRequestValidationException)
            //{
            //    filterContext.Result = Json(new { success = false, err = "操作失败，不允许输入脚本！" });
            //    filterContext.ExceptionHandled = true;
            //    await base.OnExceptionAsync(filterContext);
            //    return;
            //}

            if (WebConfig.EnvironmentType == "2")
            {
                filterContext.Result = CommonBLL.Goto500Error();
            }

            await base.OnExceptionAsync(filterContext);
        }
    }
}
