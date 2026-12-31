using Mallcoo.AspNetCore.MP;
using Mc.MPUserIdentity.AuthService.Client.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.MemberPro.MP.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckLoginAttribute : CheckLoginBaseAttribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="callbackUrl"></param>
        /// <param name="order"></param>
        /// <param name="isCrossDomain"></param>
        public CheckLoginAttribute(string callbackUrl = null, int order = 10, bool isCrossDomain = false)
            : base(Core.WebConfig.Site_Passport, Core.WebConfig.SiteDomain, Core.WebConfig.SiteDomain, true, order)
        {

        }
    }
}