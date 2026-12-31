using Mc.MPUserIdentity.AuthService.Client.WebApi;
using ShoppingMall.CMS.BusinessModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;

namespace ShoppingMall.CMS.Service.HostWeb.Filters
{
    /// <summary>
    /// 登录验证过滤器
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckLoginAttribute : CheckTokenAttribute
    {
        #region 初始化


        private static Result result = new Result()
        {
            Code = CodeEnum.NotLogin,
            Message = "您尚未登录，请先登录后再进行操作"
        };

        public static new Func<HttpResponseMessage> MustLoginResponse = () => new HttpResponseMessage()
        {
            Content = new ObjectContent<Result>(result, new System.Net.Http.Formatting.JsonMediaTypeFormatter())
        };

        #endregion

        /// <summary>
        /// 有参构造函数
        /// </summary>
        /// <param name="callbackUrl"></param>
        /// <param name="order"></param>
        /// <param name="isCrossDomain"></param>
        public CheckLoginAttribute(string callbackUrl = null, int order = 10, bool isCrossDomain = false)
            : base(MustLoginResponse, "", "", callbackUrl, true)
        {
        }
    }
}