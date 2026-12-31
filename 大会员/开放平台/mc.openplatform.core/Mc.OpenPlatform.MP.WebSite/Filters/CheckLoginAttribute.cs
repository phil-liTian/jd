using Mc.OpenPlatform.MP.WebSite.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Mallcoo.AspNetCore.MP;
using Org.BouncyCastle.Asn1.Ocsp;
using System.IO;
using System.Text;

namespace Mc.OpenPlatform.MP.WebSite.Filters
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

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);
        }
    }
}