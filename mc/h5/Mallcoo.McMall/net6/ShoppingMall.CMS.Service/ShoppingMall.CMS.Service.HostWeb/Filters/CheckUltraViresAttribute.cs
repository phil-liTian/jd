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
    /// 越权判断
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public class CheckUltraViresAttribute : ActionFilterAttribute, IActionFilter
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
            if (argDict != null && argDict.Count > 0)
            {
                var arg = argDict.FirstOrDefault(x => x.Key.ToLower() == "mallid");
                if (arg.Key != null)
                {
                    var hasVires = CheckLoginUtil.CheckCurrentUserHasMallPermission(mallID: Convert.ToInt64(arg.Value));
                    if (!hasVires)
                    {
                        actionContext.Result = jsonResponse;
                    }
                    base.OnActionExecuting(actionContext);
                    return;
                }
                var paramss = actionContext.ActionDescriptor.Parameters;
                if (paramss.Count > 0)
                {
                    object parameterInfo = actionContext.ActionArguments[paramss[0].Name];
                    var itemType = paramss[0].ParameterType;
                    PropertyInfo[] infos = itemType.GetProperties();
                    var info = infos.FirstOrDefault(x => x.Name.ToLower() == "mallid");
                    if (info != null)
                    {
                        var mallId = parameterInfo.GetType().GetProperty(info.Name).GetValue(parameterInfo);
                        var hasVires = CheckLoginUtil.CheckCurrentUserHasMallPermission(mallID: Convert.ToInt64(mallId));
                        if (!hasVires)
                        {
                            actionContext.Result = jsonResponse;
                        }
                        base.OnActionExecuting(actionContext);
                        return;
                    }
                }
            }
            actionContext.Result = jsonResponse;
            base.OnActionExecuting(actionContext);
        }
    }
}