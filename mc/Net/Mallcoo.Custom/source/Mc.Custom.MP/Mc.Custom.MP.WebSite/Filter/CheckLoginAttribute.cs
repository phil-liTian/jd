
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite;
using Mc.Custom.MP.WebSite.Controllers;
using Mc.MPUserIdentity.AuthService.Client;
using Mc.MPUserIdentity.AuthService.Client.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace Mc.Custom.MP.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class CheckLoginAttribute : CheckTokenAttribute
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

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);
            var control = filterContext.Controller as BaseController;
            if (control != null && control.Identity != null&&control.ControllBasebusiness!=null&& control.Identity.CMSUser!=null)
            {
                control.ControllBasebusiness.CurrentUser = new User()
                {
                    UserId = control.Identity.CMSUser.ID,
                    UserName = control.Identity.CMSUser.Name,
                    MallName = control.Identity.CMSUser.MallName,
                    NickName = control.Identity.CMSUser.NickName,
                    RealName = control.Identity.CMSUser.RealName,
                    Mobile = control.Identity.CMSUser.Mobile,
                    Company = control.Identity.CMSUser.Company,
                    IdentityType =(int) control.Identity.CMSUser.IdentityType,
                    Email = control.Identity.CMSUser.Email,
                    AuthType = control.Identity.CMSUser.AuthType,
                    MallIDList = control.Identity.CMSUser.MallIDList
                };
            }
        }
    }
}