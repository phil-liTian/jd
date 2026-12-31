using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ShoppingMall.ClientApp.Service.HostWeb.Controllers;
using ShoppingMall.ClientApp.Service.HostWeb.Exceptions;

namespace ShoppingMall.ClientApp.Service.HostWeb.Filters
{
    [AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    public class ExceptionProcessAttribute : ExceptionFilterAttribute
    {

        public override void OnException(ExceptionContext context)
        {
            //if (context.Exception is MustLoginException)
            //{
            //    context.Result = new JsonResult(BaseApiController.MustLogin());
            //}
            //else
            //{
            context.Result = new JsonResult(BaseApiController.Error(context.Exception));
            //}
            base.OnException(context);
        }
    }
}
