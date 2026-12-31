using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace Mc.MemberPro.ClientApp.WebSite.Filters
{
    /// <summary>
    /// CheckUserToken（没有登陆时不报错）
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class CheckUserToken_NotThrowAttribute : CheckUserTokenAttribute
    {
        public override Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            base.IsThrowException = false;
            return base.OnActionExecutionAsync(context, next);
        }
    }
}