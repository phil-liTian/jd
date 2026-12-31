using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http.Filters;
using System.Net.Http;
using ShoppingMall.ClientApp.Service.HostWeb.Exceptions;
using ShoppingMall.CMS.Service.HostWeb.Controllers;

namespace ShoppingMall.CMS.Service.HostWeb.Filters
{
    /// <summary>
    /// ExceptionProcessAttribute
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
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
            if (actionExecutedContext.Exception is NotHasPermissionException)
            {
                actionExecutedContext.Response = actionExecutedContext.Request.CreateResponse(BaseApiController.NotHasPermission());
            }
            else
            {
                actionExecutedContext.Response = actionExecutedContext.Request.CreateResponse(BaseApiController.Error(actionExecutedContext.Exception)); 
            }
            base.OnException(actionExecutedContext);
        }
        
    }
}
