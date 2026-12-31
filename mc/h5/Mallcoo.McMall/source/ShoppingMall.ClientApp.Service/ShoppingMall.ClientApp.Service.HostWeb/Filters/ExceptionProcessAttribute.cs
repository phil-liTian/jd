using ShoppingMall.ClientApp.Service.HostWeb.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http.Filters;
using System.Net.Http;
using ShoppingMall.ClientApp.Service.HostWeb.Controllers;

namespace ShoppingMall.ClientApp.Service.HostWeb.Filters
{
    [AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    public class ExceptionProcessAttribute : ExceptionFilterAttribute
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public ExceptionProcessAttribute()
            : base()
        {
        }

        /// <summary>
        /// OnException
        /// </summary>
        /// <param name="actionExecutedContext"></param>
        public override void OnException(HttpActionExecutedContext actionExecutedContext)
        {
            if (actionExecutedContext.Exception is MustLoginException)
            {
                actionExecutedContext.Response = actionExecutedContext.Request.CreateResponse(BaseApiController.MustLogin());
            }
            else
            {
                actionExecutedContext.Response = actionExecutedContext.Request.CreateResponse(BaseApiController.Error(actionExecutedContext.Exception));
            }
            base.OnException(actionExecutedContext);
        }

    }
}
