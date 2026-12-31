using Mc.Mobile.WebSite.Util;
using Mc.PayCenter.Client;
using Mc.PayCenter.ClientApp.API.ContractModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Responses;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Web;

namespace Mc.PayCenter.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 微信公众号支付页面
    /// </summary>
    public class MpPayController : Controller
    {
        /// <summary>
        /// 默认
        /// </summary>
        static HttpClient _client = new HttpClient()
        {
            Timeout = TimeSpan.FromMilliseconds(3000)
        };
        static string _component_appid = null;
        static readonly Log _log = new Log(nameof(MpPayController));
        static MpPayController()
        {
            _component_appid = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["component_appid"];
        }

        // GET: MpPay
        public async Task<IActionResult> Index(long mallId, string id, string resultUrl, string returnUrl, int channel = (int)PayChannel.WxMpPay, string code = "")
        {
            var url = HttpUtility.UrlEncode(SiteCommon.GetAbsoluteUri(Request));
            var response = await PayService.Instance.GetPayAccountAsync(new PayAccountRequest { OrderNo = id, Channel = (int)channel });
            if (response.Code != 1)
            {
                ViewBag.hasError = true;
                ViewBag.response = response;
                return View();
            }
            string openid = "";
            ViewBag.hasError = false;
            var account = response.Data;
            if (account.AppId != "abc")
            {
                if (string.IsNullOrEmpty(code))
                {
                    bool authed = CheckAuthed(account.AppId);
                    if (authed)
                    {
                        return Redirect($"https://open.weixin.qq.com/connect/oauth2/authorize?appid={account.AppId}&redirect_uri={url}&response_type=code&scope=snsapi_base&state=0&component_appid={_component_appid}#wechat_redirect");
                    }
                    else
                    {
                        return Redirect($"https://open.weixin.qq.com/connect/oauth2/authorize?appid={account.AppId}&redirect_uri={url}&response_type=code&scope=snsapi_base#wechat_redirect");
                    }
                }
                try
                {
                    openid = await GetOpenId(code, account, channel);
                }
                catch (Exception ex)
                {
                    return Redirect($"{WebConfig.SiteDomain_Home}error.html?msg=获取openid失败:{ex.Message}&callbackurl={HttpUtility.UrlEncode(resultUrl)}");
                }
            }
            PaySignRequest request = new PaySignRequest
            {
                Id = id,
                MallId = mallId,
                Channel = channel,
                OpenId = openid,
                ResultUrl = resultUrl,//string.Format("{0}{1}{2}{3}", SiteCommon.GetCurrentDomain(Request), mallId, "/payresult/index?id=", id),
            };
            ViewBag.ReturnUrl = returnUrl;
            _log.Info(request.OpenId);
            return View(request);
        }


        //public async Task<ActionResult> MinPay(long mallId, string id, string resultUrl, string returnUrl,  string code )
        //{
        //    if (string.IsNullOrWhiteSpace(code))
        //    {
        //        ViewBag.hasError = true;
        //        ViewBag.response = "获取code失败";
        //        return View("Index");
        //    }
        //    var url = HttpUtility.UrlEncode(SiteCommon.GetAbsoluteUri(Request));
        //    var response = await PayService.Instance.GetPayAccountAsync(new PayAccountRequest { OrderNo = id, Channel = PayChannel.WxMin });
        //    if (response.Code != 1)
        //    {
        //        ViewBag.hasError = true;
        //        ViewBag.response = response;
        //        return View("Index");
        //    }
        //    string openid;
        //    try
        //    {
        //        openid = await GetOpenId(code, response.Data, PayChannel.WxMin);
        //    }
        //    catch (Exception ex)
        //    {
        //        return
        //            Redirect(
        //                $"{WebConfig.SiteDomain_Home}error.html?msg=获取openid失败:{ex.Message}&callbackurl={HttpUtility.UrlEncode(resultUrl)}");
        //    }
        //    PaySignRequest request = new PaySignRequest
        //    {
        //        Id = id,
        //        MallId = mallId,
        //        Channel = PayChannel.WxMin,
        //        OpenId = openid,
        //        ResultUrl = resultUrl,
        //    };
        //    ViewBag.ReturnUrl = returnUrl;
        //    return View("Index",request);
        //}

        private async Task<string> GetOpenId(string code, PayAccountResponse account, int channel)
        {
            var url = $"https://api.weixin.qq.com/sns/oauth2/access_token?appid={account.AppId}&secret={account.Secret}&code={code}&grant_type=authorization_code";
            if (channel == (int)PayChannel.WxMin)
            {
                url = $"https://api.weixin.qq.com/sns/jscode2session?appid={account.AppId}&secret={account.Secret}&js_code={code}&grant_type=authorization_code";
            }
            var response = await _client.GetStringAsync(url);
            var obj = JObject.Parse(response);
            if (response.Contains("errmsg"))
            {
                throw new Exception(obj["errmsg"]?.ToString());
            }
            return obj["openid"]?.ToString();
        }

        /// <summary>
        /// 判断是否是已经授权给服务商的公众号
        /// </summary>
        /// <param name="appid"></param>
        /// <returns></returns>
        private bool CheckAuthed(string appid)
        {
            if (!string.IsNullOrEmpty(appid))
            {
                try
                {
                    var res = Mc.OPService.Client.APIClient.GetInstance.IsPayMpAuthorized(new OPService.ContractModel.IsPayMpAuthorizedRequest
                    {
                        AppID = appid,
                    });
                    return res.Code == OPService.Code.CodeEnum.Success && res.Data;
                }
                catch (Exception ex)
                {
                    _log.Error(ex);
                }
            }
            return false;
        }
    }
}