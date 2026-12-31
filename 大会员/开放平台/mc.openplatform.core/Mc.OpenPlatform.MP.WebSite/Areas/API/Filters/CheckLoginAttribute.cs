using Mallcoo.AspNetCore.MP;
using Mc.OpenPlatform.MP.Code;
using Mc.OpenPlatform.MP.ContractModel;
using Mc.OpenPlatform.MP.WebSite.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using Nest;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;

namespace Mc.OpenPlatform.MP.WebSite.Areas.API.Filters
{
    /// <summary>
    /// 登录验证过滤器
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckLoginAttribute : CheckLoginBaseAttribute
    {
        #region 初始化

        private static MPResponse res = new MPResponse()
        {
            Code = MPCode.NotLogin,
            Message = MPCode.NotLogin.Description()
        };
        public static Func<HttpRequestMessage, HttpResponseMessage> MustLoginResponse = req => new HttpResponseMessage()
        {
            Content = new ObjectContent<MPResponse>(res
                , new System.Net.Http.Formatting.JsonMediaTypeFormatter())
        };

        #endregion

        /// <summary>
        /// 有参构造函数
        /// </summary>
        /// <param name="callbackUrl"></param>
        /// <param name="order"></param>
        /// <param name="isCrossDomain"></param>
        public CheckLoginAttribute(string callbackUrl = null, int order = 10, bool isCrossDomain = false)
            : base(WebConfig.Site_Passport, WebConfig.SiteDomain, callbackUrl, true)
        {

        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);
        }
    }
}