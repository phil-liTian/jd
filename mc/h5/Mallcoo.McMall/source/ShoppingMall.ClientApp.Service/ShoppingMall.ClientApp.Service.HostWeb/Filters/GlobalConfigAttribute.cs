using Raven.Rpc.IContractModel;
using System;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using System.Threading;
using System.Threading.Tasks;
using System.Net.Http;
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

        /// <summary>
        /// 构造函数
        /// </summary>
        public GlobalConfigAttribute()
            : base()
        {

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="actionContext"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task OnActionExecutingAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
        {
            if (actionContext.ControllerContext.Controller is Controllers.BaseApiController)
            {
                var controller = actionContext.ControllerContext.Controller as Controllers.BaseApiController;
                RequestModel reqModel = null;

                foreach (var arg in actionContext.ActionArguments)
                {
                    reqModel = (arg.Value as RequestModel);
                    if (reqModel != null) { break; }
                }

                if (reqModel == null && actionContext.Request.Content != null)
                {
                    reqModel = await actionContext.Request.Content.ReadAsAsync<RequestModel>(WebApiConfig.MediaTypeFormatters);
                    if (reqModel != null)
                    {
                        actionContext.ActionArguments.Add(Guid.NewGuid().ToString("N"), reqModel);
                    }
                }

                #region  新版电商专属代码
                //从地址栏中取mallID的值
                string querystring = actionContext.ControllerContext.Request.RequestUri.Query;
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

                long mid = Convert.ToInt64(dataDict.GetValue("_mid"));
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
            await base.OnActionExecutingAsync(actionContext, cancellationToken);
        }

        public override Task OnActionExecutedAsync(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken)
        {
            if (actionExecutedContext.Exception != null)
            {
                actionExecutedContext.Response = actionExecutedContext.Request.CreateResponse(BaseApiController.Error(actionExecutedContext.Exception));
            }

            if (actionExecutedContext.Response != null
                && actionExecutedContext.Response.Headers != null)
            {
                actionExecutedContext.Response.Headers.Add("Access-Control-Allow-Origin", "*");
                actionExecutedContext.Response.Headers.Add("Access-Control-Allow-Headers", "Content-Type,Accept");
                actionExecutedContext.Response.Headers.Add("Access-Control-Allow-Methods", "GET,PUT,POST,DELETE,OPTIONS");
            }

            return base.OnActionExecutedAsync(actionExecutedContext, cancellationToken);
        }
    }
}