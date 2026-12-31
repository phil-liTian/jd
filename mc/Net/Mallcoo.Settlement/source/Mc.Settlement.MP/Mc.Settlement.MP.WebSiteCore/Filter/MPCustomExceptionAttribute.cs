using Mc.Settlement.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;

namespace Mc.Settlement.MP.WebSite.Filter
{
    public class MPCustomExceptionAttribute : ExceptionFilterAttribute
    {
        public override Task OnExceptionAsync(ExceptionContext filterContext)
        {
            // TODO: 异常
            //if (filterContext.Exception is HttpRequestValidationException)
            //{
            //    filterContext.Result = new JsonResult(new { success = false, err = "操作失败，不允许输入脚本！" });
            //    filterContext.ExceptionHandled = true;
            //    return base.OnExceptionAsync(filterContext);
            //}

            if (WebConfig.EnvironmentType == "2")
            {
                var err = JsonConvert.SerializeObject(filterContext.Exception);
                CommonBLL.GotoError(msg: "异常：" + filterContext.Exception.Message + "--" + err);

            }
            return base.OnExceptionAsync(filterContext);
        }
    }
}
