using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Mc.CardVoucher.MP.WebSite.Areas.API.Filters;

public class CustomJsonSerializerSettingsAttribute : ActionFilterAttribute
{
    public class CustomJsonResult : IActionResult
    {
        // public CustomJsonResult(object value) : base(value)
        // {
        //     // SerializerSettings = new JsonSerializerSettings
        //     // {
        //     //     ContractResolver = new DefaultContractResolver()
        //     // };
        //     
        // }
        private readonly object _value;

        public CustomJsonResult(object value)
        {
            _value = value;
        }

        public async Task ExecuteResultAsync(ActionContext context)
        {
            var response = context.HttpContext.Response;
            response.ContentType = "application/json";

            var json = JsonConvert.SerializeObject(_value, new JsonSerializerSettings
            {
                ContractResolver = new DefaultContractResolver()
            });

            await response.WriteAsync(json);
        }
    }
    public override void OnActionExecuted(ActionExecutedContext context)
    {
        if (context.Result is ObjectResult objectResult)
        {
            context.Result = new CustomJsonResult(objectResult.Value);
        }
        base.OnActionExecuted(context);
    }
}