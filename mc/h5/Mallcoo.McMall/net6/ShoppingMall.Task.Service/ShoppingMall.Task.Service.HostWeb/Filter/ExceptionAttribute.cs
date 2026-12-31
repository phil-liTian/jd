using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using Polly;
using ShoppingMall.Task.OrderService;
using System.Text;

namespace ShoppingMall.Task.Service.HostWeb.Filter
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    public class ExceptionAttribute : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext actionExecutedContext)
        {
            string tradeId = Loger.GetInstance.TraceId();
            Loger.GetInstance.LogError($"{actionExecutedContext.HttpContext.Request.Path}", actionExecutedContext.Exception, tradeId);
            var response = new JobResponse
            {
                Code = -1,
                Message = actionExecutedContext.Exception?.Message ?? string.Empty
            };
            actionExecutedContext.Result = new JsonResult(response)
            {
                StatusCode = StatusCodes.Status200OK,
                ContentType = "application/json"
            };

            //actionExecutedContext.Response = new System.Net.Http.HttpResponseMessage()
            //{
            //    StatusCode = System.Net.HttpStatusCode.OK,
            //    Content = new StringContent(JsonConvert.SerializeObject(new JobResponse()
            //    {
            //        Code = -1,
            //        Message = actionExecutedContext?.Exception?.Message ?? ""
            //    }), Encoding.GetEncoding("UTF-8"), "application/json"),
            //};
            base.OnException(actionExecutedContext);
        }
    }
}
