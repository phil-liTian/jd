using MongoDB.Bson.IO;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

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
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            var argDict = actionContext.ActionArguments;
            var result = Result.Error(CodeEnum.PermissionDenied, "没有权限");
            var resp = new HttpResponseMessage { Content = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(result), Encoding.GetEncoding("UTF-8"), "application/json") };
            if (argDict != null && argDict.Count > 0)
            {
                var arg = argDict.FirstOrDefault(x => x.Key.ToLower() == "mallid");
                if (arg.Key != null)
                {
                    var hasVires = CheckLoginUtil.CheckCurrentUserHasMallPermission(mallID: Convert.ToInt64(arg.Value));
                    if (!hasVires)
                    {
                        actionContext.Response = resp;
                    }
                    base.OnActionExecuting(actionContext);
                    return;
                }
                var paramss = actionContext.ActionDescriptor.GetParameters();
                if (paramss.Count > 0)
                {
                    object parameterInfo = actionContext.ActionArguments[paramss[0].ParameterName];
                    var itemType = paramss[0].ParameterType;
                    PropertyInfo[] infos = itemType.GetProperties();
                    var info = infos.FirstOrDefault(x => x.Name.ToLower() == "mallid");
                    if (info != null)
                    {
                        var mallId = parameterInfo.GetType().GetProperty(info.Name).GetValue(parameterInfo);
                        var hasVires = CheckLoginUtil.CheckCurrentUserHasMallPermission(mallID: Convert.ToInt64(mallId));
                        if (!hasVires)
                        {
                            actionContext.Response = resp;
                        }
                        base.OnActionExecuting(actionContext);
                        return;
                    }
                }
            }
            actionContext.Response = resp;
            base.OnActionExecuting(actionContext);
        }
    }
}