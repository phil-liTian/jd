using Mallcoo.AspNetCore.MP;
using Mc.CardVoucher.Enum;

namespace Mc.CardVoucher.MP.WebSite.Areas.API.Filters
{
    /// <summary>
    /// 登录验证过滤器
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckLoginAttribute : CheckLoginBaseAttribute
    {
        #region 初始化

        private static Mc.CardVoucher.ContractModel.MPResponse res = new ContractModel.MPResponse()
        {
            Code = Enum.Code.NotLogin,
            Message = Enum.Code.NotLogin.Description()
        };

        public static new Func<HttpResponseMessage> MustLoginResponse = () => new HttpResponseMessage()
        {
            Content = new ObjectContent<ContractModel.MPResponse>(res, new System.Net.Http.Formatting.JsonMediaTypeFormatter())
        };

        #endregion

        /// <summary>
        /// 有参构造函数
        /// </summary>
        /// <param name="callbackUrl"></param>
        /// <param name="order"></param>
        /// <param name="isCrossDomain"></param>
        public CheckLoginAttribute(string callbackUrl = null, int order = 10, bool isCrossDomain = false)
            : base(Mc.CardVoucher.MP.WebSite.Core.WebConfig.Site_Passport, Mc.CardVoucher.MP.WebSite.Core.WebConfig.SiteDomain, callbackUrl, true)
        {
        }
    }
}