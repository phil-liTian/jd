using Mc.MPUserIdentity.AuthService.Client.Mvc;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Controllers;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Core;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Filters
{
    /// <summary>
    ///  Token检查过滤器
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class CheckLoginAttribute : CheckTokenAttribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="callbackUrl"></param>
        /// <param name="order"></param>
        /// <param name="isCrossDomain"></param>
        public CheckLoginAttribute(string callbackUrl = null)
            : base(WebConfig.LoginUrl, WebConfig.SiteDomain, callbackUrl, true)
        {

        }
    }
}