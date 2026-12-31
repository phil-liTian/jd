using Mc.CatCoupon.Util;
using Mc.Mobile.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using System.Web;

namespace Mc.CatCoupon.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 基础控制器
    /// </summary>
    [Mc.Mobile.WebSite.Util.Filters.Theme]
    [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]
    public class BaseController : Mc.Mobile.WebSite.Util.Controllers.BasicController
    {
        private static char[] split = new[] { ',' };

        /// <summary>
        /// 获取uid
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetUID()
        {
            ClientUser.Auth.CacheClient.UserAuthClient userAuthClient=  Request.HttpContext.RequestServices.GetRequiredService<ClientUser.Auth.CacheClient.UserAuthClient>();
            var token = Request.Query[SiteCommon.Cookie_TokenName].ToString();
            if (string.IsNullOrWhiteSpace(token))
            {
                token = SiteCommon.GetCookie(SiteCommon.Cookie_TokenName);
            }
            if (!string.IsNullOrWhiteSpace(token))
            {
                token = HttpUtility.UrlDecode(token);
                var _temp = token.Split(split, StringSplitOptions.RemoveEmptyEntries);

                var res = await userAuthClient.GetUIDByTokenAsync(_temp[0]);
                
                if (res.Data > 0)
                {
                    return res.Data;
                }
            }
            return 0;
        }

        /// <summary>
        /// 生成微信JS-SDK权限配置
        /// </summary>
        /// <param name="url">请求页面url</param>
        /// <returns></returns>
        public IDictionary<string, string> GetWxConfig_Async(string url = "")
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return new Dictionary<string, string>();
            }

            IDictionary<string, string> parameters = new Dictionary<string, string>();
            var req = new Mc.OPService.ContractModel.SigParamsPostRequest() { MallID = MallID, SigUrl = url };
            var resx = Mc.OPService.Client.APIClient.GetInstance.GetSigParams(req);
            if (resx != null && resx.Code == Mc.OPService.Code.CodeEnum.Success && resx.Data != null)
            {
                parameters.Add("appId", resx.Data.appid);
                parameters.Add("noncestr", resx.Data.noncestr);
                parameters.Add("signature", resx.Data.signature);
                parameters.Add("timestamp", resx.Data.timestamp);
            }

            return parameters;
        }

        public RedirectResult GotoError(string msg, string callBackUrl = "")
        {
            if (string.IsNullOrEmpty(msg))
            {
                msg = "未知错误";
            }
            if (string.IsNullOrEmpty(callBackUrl))
            {
                callBackUrl = BasicWebConfig.SiteDomain_Home + MallID;
            }
            var redirectUrl = string.Format("{0}/Error/Index/?msg={1}&callbackUrl={2}", BasicWebConfig.SiteDomain_Home + MallID, msg, callBackUrl);
            return Redirect(redirectUrl);
        }
    }
}