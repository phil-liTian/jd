using System.Web;
using Mc.Mobile.WebSite.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Incentive.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 基础控制器
    /// </summary>
    [Mc.Mobile.WebSite.Util.Filters.Theme]
    [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]
    //[Filters.CheckAppStore]
    public class BaseController : Mc.Mobile.WebSite.Util.Controllers.BasicController
    {
        #region 初始化

        private static char[] split = new[] { ',' }; 

        #endregion

        //#region 获取uid

        ///// <summary>
        ///// 获取uid
        ///// </summary>
        ///// <returns></returns>
        //public async Task<long> GetUID()
        //{
        //    var token = Request.QueryString[SiteCommon.Cookie_TokenName];
        //    if (string.IsNullOrWhiteSpace(token))
        //    {
        //        token = SiteCommon.GetCookie(SiteCommon.Cookie_TokenName);
        //    }
        //    if (!string.IsNullOrWhiteSpace(token))
        //    {
        //        token = HttpUtility.UrlDecode(token);
        //        var _temp = token.Split(split, StringSplitOptions.RemoveEmptyEntries);

        //        var res = await ClientUser.Auth.CacheClient.UserAuthClient.GetUIDByTokenAsync(_temp[0]);

        //        if (res.Data > 0)
        //        {
        //            return res.Data;
        //        }
        //    }
        //    return 0;
        //} 

        //#endregion

        #region 生成微信JS-SDK权限配置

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

        #endregion

        #region 跳转错误页面

        /// <summary>
        /// 跳转错误页面
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="callBackUrl"></param>
        /// <param name="hn">页面标题</param>
        /// <param name="type">页面展示风格（1：暂无数据，2：链接失败，3：操作成功，4：操作失败）</param>
        /// <returns></returns>
        public static RedirectResult GotoError(string msg, string callBackUrl = "", string hn = "出错", int type = 1)
        {
            if (string.IsNullOrEmpty(msg))
            {
                msg = "未知错误";
            }
            if (string.IsNullOrEmpty(callBackUrl))
            {
                callBackUrl = BasicWebConfig.SiteDomain_Home + HttpContextData.MallID;
            }
            msg = HttpUtility.UrlEncode(msg);
            var redirectUrl = string.Format("{0}/Error/Index/?msg={1}&callbackUrl={2}&hn={3}&type={4}", BasicWebConfig.SiteDomain_Home + HttpContextData.MallID, msg, callBackUrl, HttpUtility.UrlEncode(hn), type);
            RedirectResult r = new RedirectResult(redirectUrl);
            return r;
        }

        #endregion
    }
}