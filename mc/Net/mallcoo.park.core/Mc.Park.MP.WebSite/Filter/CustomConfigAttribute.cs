using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
namespace Mc.Park.MP.WebSite.Filter
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class CustomConfigAttribute: ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            try
            {
                string origin = filterContext.HttpContext.Request.Headers["origin"].ToString();
                filterContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Origin", origin);
                filterContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Headers", "Content-Type,Accept");
                filterContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Methods", "GET,PUT,POST,DELETE,OPTIONS");
                filterContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Credentials", "true");
            }
            catch (Exception)
            {
            }

            base.OnActionExecuted(filterContext);
        }
    }
}