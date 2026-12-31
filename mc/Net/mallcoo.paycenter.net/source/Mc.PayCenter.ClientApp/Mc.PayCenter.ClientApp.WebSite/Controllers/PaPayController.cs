using Mc.ClientUser.Auth.CacheClient;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mobile.WebSite.Util;
using Mc.Mobile.WebSite.Util.Filters;
using Mc.PayCenter.Client;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using Microsoft.AspNetCore.Mvc;
using System.Web;
using HtmlString = Microsoft.AspNetCore.Html.HtmlString;

namespace Mc.PayCenter.ClientApp.WebSite.Controllers
{
    public class PaPayController : BaseController
    {
        private readonly UserAuthClient userAuthClient;
        public PaPayController(Mc.ClientUser.Auth.CacheClient.UserAuthClient _userAuthClient)
        {
            this.userAuthClient = _userAuthClient;
        }


        [CheckLogin]
        // GET: PaPay
        public async Task<ActionResult> Index(string id, string returnUrl,string accessToken = "")
        {
            //如果没有token
            if (string.IsNullOrEmpty(accessToken))
            {
                var request = new UserGetRequest { UID = await GetUidAsync(), MallID = MallID };
                var userresponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(request);
                if (string.IsNullOrEmpty(userresponse?.Data?.Mobile))
                {
                    var url = HttpUtility.UrlEncode(Request.GetAbsoluteUri());
                    return Redirect($"{BasicWebConfig.SiteDomain_UserCenter}{MallID}/bindmobile?redirectUrl={url}");
                }
                ViewBag.Success = true;
                return View();
            }
            var response = await PayService.Instance.PayInvokeAsync(new PayRequest { OrderNo = id, Channel = (int)PayChannel.PaPay, OpenId = accessToken });
            HtmlString html = new HtmlString("");
           var success = false;
            if (response.Code != 1)
                ViewBag.Message = response.Message.Replace("\r\n", "");
            else
            {
                html = new HtmlString(response.Data.PaPayParams.SubmitHtml);
                success = true;
            }

            ViewBag.Html = html;
            ViewBag.Success = success;
            return View();
        }
        private static char[] split = new[] { ',' };
 

        /// <summary> 
        /// 获取uid
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetUidAsync()
        {
            var token = Request.Query[SiteCommon.Cookie_TokenName];
            if (string.IsNullOrWhiteSpace(token))
            {
                token = SiteCommon.GetCookie(SiteCommon.Cookie_TokenName);
            }
            if (!string.IsNullOrWhiteSpace(token))
            {
                token = HttpUtility.UrlDecode(token);
                var _temp = token.ToString().Split(split, StringSplitOptions.RemoveEmptyEntries);

                var res = await userAuthClient.GetUIDByTokenAsync(_temp[0]);
                if (res.Data > 0)
                {
                    return res.Data;
                }
            }
            return 0;
        }


    }
}