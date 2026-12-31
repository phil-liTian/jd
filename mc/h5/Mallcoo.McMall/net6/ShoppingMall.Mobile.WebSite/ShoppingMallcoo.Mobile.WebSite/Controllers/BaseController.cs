using Mc.Mall.Enum;
using Mc.Mobile.WebSite.Util;
using Mc.Mobile.WebSite.Util.Controllers;
using Mc.Mobile.WebSite.Util.Filters;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ShoppingMall.Mobile.WebSite.Core;
using ShoppingMall.Mobile.WebSite.Core.APIClient;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.Mobile.WebSite.Controllers
{
    [Theme(null, "mobile/theme/custom{ph}/{id}/css/ec/them.css")]
    //[ThridPlatformAuthID]
    public abstract class BaseController : BasicController
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        protected long? ShopID { get; private set; }

        //private static char[] split = new[] { ',' };

        /// <summary>
        /// 获取uid
        /// </summary>
        /// <returns></returns>
        //public long GetUID()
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

        //        var res = Mc.ClientUser.Auth.CacheClient.UserAuthClient.GetUIDByToken(_temp[0]);
        //        if (res.Data > 0)
        //        {
        //            return res.Data;
        //        }
        //    }
        //    return 0;
        //}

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

        /// <summary>
        /// 跳转到来源商场的开通会员卡页面
        /// </summary>
        /// <returns></returns>
        public RedirectResult RedirectOBC_Source()
        {
            if (Mc.Util.Version.IsSPMall(MallID))
            {
                var url = string.Format("{0}{1}/obc?callbackUrl={2}", BasicWebConfig.SiteDomain_UserCenter, Core.HttpContextData.SourceMallID, HttpUtility.UrlEncode(SiteCommon.GetAbsoluteUri(Request)));
                return Redirect(url);
            }
            else
            {
                //临时处理 TODO
                throw new Exception("不支持跳转会员开卡页");
            }
        }
    }
}