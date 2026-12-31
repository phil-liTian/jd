using Mc.OpenPlatform.MP.WebSite.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.ComponentModel.DataAnnotations;

namespace Mc.OpenPlatform.MP.WebSite.Filter
{
    public class CustomExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext filterContext)
        {
            if (filterContext.Exception is ValidationException) { 
            
                filterContext.Result = new JsonResult(new { success = false, err = "操作失败，不允许输入脚本！" });
                filterContext.ExceptionHandled = true;
            }
            else
            {
                if (WebConfig.EnvironmentType == 2)
                {
                    WebConfig.Goto500Error();
                }
            }
        }
    }
}
