using Mc.HF.ContractModels;
using Newtonsoft.Json;
using ShoppingMall.Task.OrderService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http.Filters;

namespace ShoppingMall.Task.Service.HostWeb
{

    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    public class ExceptionAttribute : ExceptionFilterAttribute
    {
        public override void OnException(HttpActionExecutedContext actionExecutedContext)
        {
            string tradeId = Loger.GetInstance.TraceId();
            Loger.GetInstance.LogError($"{actionExecutedContext.Request.RequestUri.AbsolutePath}", actionExecutedContext.Exception, tradeId);
            actionExecutedContext.Response = new System.Net.Http.HttpResponseMessage()
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new StringContent(JsonConvert.SerializeObject(new JobResponse()
                {
                    Code = -1,
                    Message = actionExecutedContext?.Exception?.Message ?? ""
                }), Encoding.GetEncoding("UTF-8"), "application/json"),
            };
            base.OnException(actionExecutedContext);
        }
    }
}