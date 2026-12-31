using Mallcoo.AspNetCore.MP;
using Mc.ClientUser.MP.HostApi.Controllers;
using Mc.ClientUser.MP.HostApi.Extensions;
using Mc.ClientUser.MP.HostApi.Util;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.MessageCenter.Protocol.Std;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MongoDB.Repository;
using Newtonsoft.Json;
using RabbitMQ.Client.Framing.Impl;
using System.Reflection;
using System.Text;

namespace Mc.ClientUser.MP.HostApi.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class MallPermissionAttribute : ActionFilterAttribute
    {
        public string RedirectType { get; set; }
        public MallPermissionAttribute()
        {
            Order = 12;
        }
        public override void OnActionExecuting(ActionExecutingContext actionContext)
        {
            var argDict = actionContext.ActionArguments;
            var result =  new ResponseModel();
            result.Code = -1;
            result.Message = "没有权限";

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