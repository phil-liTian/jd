using Mc.ClientUser.Auth.CacheClient;
using Mc.Mobile.WebSite.Util;
using Mc.Mobile.WebSite.Util.Controllers;
using Mc.Mobile.WebSite.Util.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Web;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{

    [Mc.Mobile.WebSite.Util.Filters.Theme]
    [ThirdPlatformAuthID]
    public class BaseController : BasicController
    {
        private static char[] split = new[] { ',' };
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            base.OnActionExecuted(context);
        }
        /// <summary>
        /// 获取uid
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetUID()
        {
            var token = Request.Query[SiteCommon.Cookie_TokenName].FirstOrDefault();
            //var token = Request.QueryString[SiteCommon.Cookie_TokenName];
            if (string.IsNullOrWhiteSpace(token))
            {
                token = SiteCommon.GetCookie(SiteCommon.Cookie_TokenName);
            }
            if (!string.IsNullOrWhiteSpace(token))
            {
                UserAuthClient _userAuthClient = Request.HttpContext.RequestServices.GetService<UserAuthClient>();
                token = HttpUtility.UrlDecode(token);
                var _temp = token.Split(split, StringSplitOptions.RemoveEmptyEntries);

                var res = await _userAuthClient.GetUIDByTokenAsync(_temp[0]);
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

        protected RedirectResult ViewError(string msg)
        {
            return new RedirectResult("~/error/index?msg=" + msg);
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
