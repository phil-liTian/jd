using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Mobile.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Content.ClientApp.WebSite.Controllers
{
    public class SurveyController : BaseController
    {
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]
        public async Task<ActionResult> Index(string wid)
        {
            var jumpUrl = getUrl() + $"survey/Index?mid={MallID}&wid={wid}";
            return Redirect(jumpUrl);
            if ((await GetUID()) == 0)
            {
                var isWXApp = Request.IsFromWeiXinApple();
                if (isWXApp)
                {
                    var _liteApp_GetToken_Url = HttpUtility.UrlEncode($"/pages/identity/identity?redirectUrl={HttpUtility.UrlEncode(Request.GetAbsoluteUri()) + "&isGoSuccessPage=0&_ops_id=12"}");
                    // 如果是微信小程序
                    var liteAppUrl = $"{WebConfig.SiteDomain_LiteApp}{MallID}/MP/AcceptWeiXinOpenID?callbackUrl={_liteApp_GetToken_Url}";
                    return Redirect(liteAppUrl);
                }
                else
                {
                    return Redirect(WebConfig.SiteDomain_UserCenter_WebSite + MallID + "/login?redirectUrl=" + HttpUtility.UrlEncode(Request.GetAbsoluteUri()) + "&isGoSuccessPage=0&_ops_id=12");
                }
            }
            var redirectUrl = WebConfig.SiteDomain_WebSite + MallID + "/survey/awards?wid=" + wid;
            return Redirect((await Client.APIClient.GetInstance.GetSurveyUrl(new SurveyUrlRequest() { wid = wid, url = redirectUrl })).Data);
        }

        public async Task<ActionResult> Awards(string wid)
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }

        private string getUrl()
        {
            string url = "";
            switch (WebConfig.EnvironmentType)
            {
                case "1":
                    url = "https://m-p.mallcoo.cn/v/view/";
                    break;
                case "0":
                    url = "https://m-t.mallcoo.cn/v/view/";
                    break;
                default:
                    url = "https://m-bms.cmsk1979.com/v/view/";
                    break;

            }
            return url;
        }

    }
}