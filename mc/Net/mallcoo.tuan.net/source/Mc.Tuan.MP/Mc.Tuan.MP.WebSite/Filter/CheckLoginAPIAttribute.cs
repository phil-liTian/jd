using Mallcoo.AspNetCore.MP;
using Mc.MPUserIdentity.AuthService.Client.Mvc;
using Mc.Tuan.MP.WebSite.Models;
using Mc.Tuan.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.Tuan.MP.WebSite.Filter
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckLoginAPIAttribute: CheckLoginBaseAttribute
    {
        #region 初始化

        private static ResponseModel res = new ResponseModel()
        {
            Code = 602,
            Message = "没有登录"
        };
        public static Func<HttpRequestMessage, HttpResponseMessage> MustLoginResponse = req => new HttpResponseMessage()
        {
            Content = new ObjectContent<ResponseModel>(res
                , new System.Net.Http.Formatting.JsonMediaTypeFormatter())
        };

        #endregion

        /// <summary>
        /// 有参构造函数
        /// </summary>
        /// <param name="callbackUrl"></param>
        /// <param name="order"></param>
        /// <param name="isCrossDomain"></param>
        public CheckLoginAPIAttribute(string callbackUrl = null, int order = 10, bool isCrossDomain = false)
            : base(WebConfig.Site_Passport, WebConfig.SiteDomain, callbackUrl, true)
        {

        }

        public override void OnActionExecuting(ActionExecutingContext actionContext)
        {
            base.OnActionExecuting(actionContext);
        }
    }
}