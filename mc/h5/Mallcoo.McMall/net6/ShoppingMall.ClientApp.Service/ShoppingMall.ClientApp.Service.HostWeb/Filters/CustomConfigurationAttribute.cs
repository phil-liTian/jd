using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ShoppingMall.ClientApp.Service.HostWeb.Controllers;
using ShoppingMall.ClientApp.Service.HostWeb.Exceptions;

namespace ShoppingMall.ClientApp.Service.HostWeb.Filters
{
    //[AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    //public class CustomConfigurationAttribute : ActionFilterAttribute, IActionFilter
    //{

    //    public override void OnActionExecuted(ActionExecutedContext context)
    //    {
    //        if (context.Exception != null)
    //        {
    //            if (context.Exception is MustLoginException)
    //            {
    //                context.Result = new JsonResult(BaseApiController.MustLogin());
    //            }
    //        }
    //        base.OnActionExecuted(context);
    //    }
    //}
}
