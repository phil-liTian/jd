using Mallcoo.AspNetCore.MP;
using Mc.Invite.MP.Util;
using Mc.Invite.MP.WebSite.Controllers;
using Mc.MPUserIdentity.AuthService.Client.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.Invite.MP.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class CheckLoginAttribute : CheckLoginBaseAttribute
    {
        //TODO:isCrossDomain被我修改为true
        /// <summary>
        /// 
        /// </summary>
        /// <param name="callbackUrl"></param>
        /// <param name="order"></param>
        /// <param name="isCrossDomain"></param>
        public CheckLoginAttribute(string callbackUrl = null, int order = 10)
            : base(WebConfig.SiteDomain_Login, WebConfig.SiteDomain_Current, callbackUrl, true, order)
        {

        }

        //public override void OnActionExecuting(ActionExecutingContext filterContext)
        //{
        //    base.OnActionExecuting(filterContext);
        //}
    }
}