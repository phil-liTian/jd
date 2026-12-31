using Mc.Park.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Mc.ClientUser.Service.ContractModel;

namespace Mc.Park.DiscountService.WebApi.Filter
{

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class GlobalExceptionAttribute : ActionFilterAttribute, IActionFilter
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            if (context.Exception != null)
            {
                if (context.Exception is TDIdentifyException)
                {
                    TDIdentifyException exception = (TDIdentifyException)context.Exception;

                    context.Result = new OkObjectResult(TDIdentifyResponse(exception.Score, exception.Result));
                    context.Exception = null;
                    context.ExceptionHandled = true;
                }

            }
            base.OnActionExecuted(context);
        }

        public static ResponseModel<TDIdentifyCModel> TDIdentifyResponse(int score, string result)
        {
            ResponseModel<TDIdentifyCModel> response = new ResponseModel<TDIdentifyCModel>();
            response.Code = -1;
            response.Message = "账号存在风险，请前往客服台寻求帮助";


            TDIdentifyCModel cModel = new TDIdentifyCModel();
            cModel.Score = score;
            cModel.Result = result;

            response.Data = cModel;
            return response;
        }
    }

    public class TDIdentifyCModel
    {
        public int Score { get; set; }

        public string Result { get; set; }
    }
}
