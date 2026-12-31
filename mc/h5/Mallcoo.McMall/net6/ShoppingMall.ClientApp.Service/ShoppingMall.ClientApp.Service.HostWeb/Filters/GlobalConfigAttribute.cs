using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Raven.Rpc.IContractModel;
using ShoppingMall.ClientApp.Service.HostWeb.Controllers;
using ShoppingMall.Web.Util;
using System.Web;

namespace ShoppingMall.ClientApp.Service.HostWeb.Filters
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class GlobalConfigAttribute : ActionFilterAttribute, IActionFilter
    {
        private static char[] split = new[] { ',' };


        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if (context.Controller is Controllers.BaseApiController)
            {
                var controller = context.Controller as Controllers.BaseApiController;
                RequestModel reqModel = null;

                foreach (var arg in context.ActionArguments)
                {
                    reqModel = (arg.Value as RequestModel);
                    if (reqModel != null) { break; }
                }

                if (reqModel == null && context.HttpContext.Request.ContentLength != null && context.HttpContext.Request.ContentLength > 0)
                {
                    reqModel = await GetRequestBody(context);
                    if (reqModel != null)
                    {
                        context.ActionArguments.Add(Guid.NewGuid().ToString("N"), reqModel);
                    }
                }

                #region  新版电商专属代码
                //从地址栏中取mallID的值
                string querystring = context.HttpContext.Request.QueryString.ToString();
                string baseUrl = null;
                var dataDict = Common.GetUrlParams(querystring, out baseUrl);

                if (reqModel == null || reqModel.Header == null || string.IsNullOrEmpty(reqModel.Header.Token))
                {
                    if (reqModel == null || reqModel.Header == null)
                    {
                        reqModel = new RequestModel { Header = new Header() };
                    }
                    reqModel.Header.Token = dataDict.GetValue("_token");
                }

                //long mid = Convert.ToInt64(dataDict.GetValue("_mid"));
                long.TryParse(dataDict.GetValue("_mid"), out long mid);
                controller.MallID = mid > 0 ? mid : 1;

                //从地址栏中取shopID的值
                long sid = 0;
                if (!string.IsNullOrEmpty(dataDict.GetValue("_sid")) && long.TryParse(dataDict.GetValue("_sid"), out sid))
                {
                    controller.ShopID = sid;
                }

                #endregion

                if (reqModel != null && reqModel.Header != null)
                {
                    if (!string.IsNullOrEmpty(reqModel.Header.Token))
                    {
                        reqModel.Header.Token = HttpUtility.UrlDecode(reqModel.Header.Token);
                        var _temp = reqModel.Header.Token.Split(split, StringSplitOptions.RemoveEmptyEntries);
                        controller.Token = _temp[0];
                        if (_temp.Length > 1)
                        {
                            controller.ProjectType = Convert.ToInt64(_temp[1]);
                        }
                    }
                }
            }

            await base.OnActionExecutionAsync(context, next);
        }

        /// <summary>
        /// 获取请求内容
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        private async Task<RequestModel> GetRequestBody(ActionExecutingContext context)
        {
            //有时候会有报错：Unexpected end of request content
            //所以尝试在此处增加try catch
            try
            {
                // 允许请求流的多次读取
                context.HttpContext.Request.EnableBuffering();
                using (var reader = new StreamReader(context.HttpContext.Request.Body, leaveOpen: true))
                {
                    var requestBody = await reader.ReadToEndAsync();

                    // 重置请求流的位置，以便后续中间件可以读取它
                    context.HttpContext.Request.Body.Position = 0;

                    // 反序列化请求内容
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<RequestModel>(requestBody);

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("GlobalConfigAttribute.GetRequestBody Error：" + ex.ToString());
            }

            return null;
        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            if (context.Exception != null)
            {
                context.Result = new JsonResult(BaseApiController.Error(context.Exception));
            }

            if (context.Result != null
                && context.HttpContext.Response.Headers != null)
            {
                context.HttpContext.Response.Headers.Add("Access-Control-Allow-Origin", "*");
                context.HttpContext.Response.Headers.Add("Access-Control-Allow-Headers", "Content-Type,Accept");
                context.HttpContext.Response.Headers.Add("Access-Control-Allow-Methods", "GET,PUT,POST,DELETE,OPTIONS");
            }

            base.OnActionExecuted(context);
        }
    }
}
