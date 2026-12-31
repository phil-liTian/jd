using Mallcoo.AspNetCore.MP;
using Mc.ClientUser.MP.HostApi.Controllers;
using Mc.ClientUser.Repository;
using Microsoft.AspNetCore.Mvc.Filters;
using MongoDB.Repository;

namespace Mc.ClientUser.MP.HostApi.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class BasicAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 
        /// </summary>
        public BasicAttribute()
        {
            Order = 11;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="filterContext"></param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {

            base.OnActionExecuting(filterContext);
        }
    }
}
