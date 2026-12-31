using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Core;
using System.Reflection;
using System.Text;

namespace ShoppingMall.CMS.Service.HostWeb.Filters
{
    /// <summary>
    /// 公共层越权处理
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public class CheckUltraViresPCLAttribute : ActionFilterAttribute, IActionFilter
    {
        /// <summary>
        /// OnActionExecuting
        /// </summary>
        /// <param name="actionContext"></param>
        public override void OnActionExecuting(ActionExecutingContext actionContext)
        {
            var argDict = actionContext.ActionArguments;
            var result = Result.Error(CodeEnum.PermissionDenied, "没有权限");
            var resp = new HttpResponseMessage { Content = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(result), Encoding.GetEncoding("UTF-8"), "application/json") };
            var jsonResponse = new ContentResult
            {
                Content = JsonConvert.SerializeObject(result),
                ContentType = "application/json",
                StatusCode = 200
            };

            var hasVires = CheckLoginUtil.CheckCurrentUserHasPCLPermission();
            if (!hasVires)
            {
                actionContext.Result = jsonResponse;
            }
            base.OnActionExecuting(actionContext);
        }
    }
}
