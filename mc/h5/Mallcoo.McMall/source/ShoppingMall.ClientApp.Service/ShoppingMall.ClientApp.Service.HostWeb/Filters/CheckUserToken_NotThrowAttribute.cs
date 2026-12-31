using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace ShoppingMall.ClientApp.Service.HostWeb.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class CheckUserToken_NotThrowAttribute : CheckUserTokenAttribute
    {
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            base.IsThrowException = false;
            base.OnActionExecuting(actionContext);
        }
    }
}