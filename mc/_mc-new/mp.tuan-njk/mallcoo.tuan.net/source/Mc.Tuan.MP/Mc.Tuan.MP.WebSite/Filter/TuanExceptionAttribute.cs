using Mc.Tuan.Entity;
using Mc.Tuan.MP.WebSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.Tuan.MP.WebSite.Filter
{
    public class TuanExceptionAttribute: Microsoft.AspNetCore.Mvc.Filters.ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext actionExecutedContext)
        {
            if (actionExecutedContext.Exception != null)
            {
                var exception = actionExecutedContext.Exception as McTuanException;
                if (exception != null)
                {
                    ResponseModel result = new ResponseModel();
                    result.Code = (int)exception.Code;
                    result.Message = "错误码:" + exception.Code + "," + exception.Message;
                    HttpResponseMessage httpResponseMessage = new HttpResponseMessage()
                    {
                        Content = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(result), System.Text.Encoding.GetEncoding("UTF-8"), "application/json")
                    };
                    actionExecutedContext.Result = new OkObjectResult(httpResponseMessage);
                }
            }
        }
    }
}