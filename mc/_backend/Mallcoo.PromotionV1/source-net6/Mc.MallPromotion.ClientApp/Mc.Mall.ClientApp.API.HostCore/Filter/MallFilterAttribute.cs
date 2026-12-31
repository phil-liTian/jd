using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using RestSharp;
using System.Text.Json.Nodes;

namespace Mc.Mall.ClientApp.API.HostCore
{
    /// <summary>
    /// 商场过滤器配置
    /// </summary>
    public class MallFilterAttribute: ActionFilterAttribute
    {
        /// <summary>
        /// 执行前
        /// </summary>
        /// <param name="context"></param>
        public override async void OnActionExecuting(ActionExecutingContext context)
        {
            var request = context.HttpContext.Request;
            var hostUrl = ""; // 域名
            var methodPath = ""; // 方法
            if (request.Host.HasValue)
            {
                hostUrl = request.Host.Value;
            }
            if (request.Path.HasValue)
            {
                methodPath = request.Path.Value;
            }
            var _mallID = 0l;
            if (hostUrl.ToLower().IndexOf(Util.WebConfig.Hui_Host.ToLower()) > -1) {                
                if (request.Method.ToLower().Equals("post"))
                {
                    try
                    {
                        request.Body.Position = 0;
                        using var requestReader = new StreamReader(request.Body);
                        var requestContent = requestReader.ReadToEnd();
                        var jsonNo = JsonObject.Parse(requestContent);
                        foreach (var item in jsonNo.AsObject())
                        {
                            if (item.Key.ToLower().IndexOf("mallid") > -1)
                            {
                                var valueM = item.Value.ToString();
                                try
                                {
                                    _mallID = long.Parse(valueM);
                                }
                                catch
                                {
                                }
                                break;
                            }
                        }
                    }
                    catch
                    {

                    }
                }
            }
            if(_mallID > 0)
            {
                var isLimit = await MallFilterUtil.GetMallLimit(_mallID);
                if (isLimit)
                {
                    var goUrl = Util.WebConfig.Flow_Domain;
                    // 说明当前商场不能使用此域名
                    /*if (!string.IsNullOrEmpty(methodPath))
                    {
                        if (methodPath.StartsWith("/")){
                            goUrl+=methodPath.Substring(1);
                        }
                        else
                        {
                            goUrl += methodPath;
                        }
                    }
                    else
                    {
                        //context.HttpContext.Response.StatusCode = 999999;
                        //goUrl += "Test/RefundCode";
                    }*/
                    goUrl += "Test/RefundCode";
                    context.HttpContext.Response.Redirect(goUrl);
                    return;
                }
            }

            base.OnActionExecuting(context);
        }


    }
}
