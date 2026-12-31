using Mallcoo.AspNetCore.MP;
using Mallcoo.LiteApp.MP.Core;
using Mallcoo.LiteApp.MP.Models;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mallcoo.LiteApp.MP.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckLoginAPIAttribute : CheckLoginBaseAttribute
    {
        #region 初始化

        private static ResponseModel res = new ResponseModel()
        {
            Code = 602,
            Message = "没有登录"
        };

        public static Func<HttpResponseMessage> mpMustLoginResponse = () => new HttpResponseMessage()
        {
            Content = new ObjectContent<ResponseModel>(res, new System.Net.Http.Formatting.JsonMediaTypeFormatter())
        };
        #endregion

        /// <summary>
        /// 有参构造函数
        /// </summary>
        /// <param name="callbackUrl"></param>
        /// <param name="order"></param>
        /// <param name="isCrossDomain"></param>
        public CheckLoginAPIAttribute(string callbackUrl = null, int order = 10, bool isCrossDomain = false)
            : base( WebConfig.Site_Passport, WebConfig.Site_LiteApp, callbackUrl, true,order)
        {

        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);
        }
    }
}