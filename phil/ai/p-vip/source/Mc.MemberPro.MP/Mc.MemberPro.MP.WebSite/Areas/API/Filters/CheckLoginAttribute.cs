using Mc.MemberPro.Code;
using Mc.MemberPro.Enum;
using Mc.MemberPro.MP.WebSite.Core;
using Mc.MPUserIdentity.AuthService.Client.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;

namespace Mc.MemberPro.MP.WebSite.Areas.API.Filters
{
    /// <summary>
    /// 登录验证过滤器
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckLoginAttribute : CheckTokenAttribute
    {
        /// <summary>
        /// 有参构造函数
        /// </summary>
        /// <param name="callbackUrl"></param>
        /// <param name="order"></param>
        /// <param name="isCrossDomain"></param>
        public CheckLoginAttribute(string callbackUrl = null, int order = 10, bool isCrossDomain = false)
            : base(WebConfig.Site_Passport, WebConfig.SiteDomain, WebConfig.SiteDomain, true, order)
        {
        }
    }
}