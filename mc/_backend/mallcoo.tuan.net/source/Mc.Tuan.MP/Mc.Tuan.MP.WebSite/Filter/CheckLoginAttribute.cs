using Mallcoo.AspNetCore.MP;
using Mc.MPUserIdentity.AuthService.Client.Mvc;
using Mc.Tuan.MP.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Tuan.MP.WebSite.Filter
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
            : base(WebConfig.Site_Passport, WebConfig.SiteDomain, callbackUrl, true, order)
        {

        }        
    }
}