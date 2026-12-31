using Mc.Content.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.ComponentModel.DataAnnotations;

namespace Mc.Content.MP.WebSite.Filters
{
    public class CustomExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            if (context.Exception is ValidationException)
            {
                context.Result = new JsonResult(new { success = false, err = "操作失败，不允许输入脚本！" });
                context.ExceptionHandled = true;
            }
            else
            {
                if (CommonBLL.IsPublished.ToLower() == "true")
                    CommonBLL.GotoError(msg: "异常：" + context.Exception.Message);
            }
        }
    }
}
