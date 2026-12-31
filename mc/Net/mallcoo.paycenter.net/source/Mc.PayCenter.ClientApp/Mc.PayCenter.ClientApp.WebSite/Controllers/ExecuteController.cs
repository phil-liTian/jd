using Mc.Mall.Enum;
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
using HtmlString = Microsoft.AspNetCore.Html.HtmlString;

namespace Mc.PayCenter.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 执行支付的行为
    /// 本方法中包含获取微信openid的等第三方openid的方式
    /// </summary>
    public class ExecuteController : BaseController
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
        static ExecuteController()
        {
            _component_appid = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["component_appid"]; 
        }

        /// <summary>
        /// 提交文本类型
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> Submit(string id, string returnUrl, int channelId)
        {
            var request = new PayRequest
            {
                OrderNo = id,
                Channel = channelId,
                ReturnUrl = returnUrl
            };
            var result = await PayService.Instance.PayInvokeAsync(request);
            var htmlString = new HtmlString("");
            if (result.Code != 1)
            {
                ViewBag.Message = result.Message.Replace("\r\n", "");
                ViewBag.Success = false;
            }
            else
            {
                htmlString = new HtmlString(result.Data.CommonPayParams.SubmitHtml);
                ViewBag.Success = true;
            }
            ViewBag.HtmlString = htmlString;
            return View();
        }

        /// <summary>
        /// 微信jssdk类型
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> WxJsSdk(long mallId, string id, string resultUrl, string returnUrl, int channel = (int)PayChannel.WxMpPay, string code = "")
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

        /// <summary>
        /// alijssdk类型
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> AliJsSdk(string id, int channelId, string orderurl = "", string auth_code = "")
        {
            string openid = "";
            ViewBag.HasError = false;
            //如果是支付宝打开页面
            if (DataSource == DataSource.AliPay)
            {
                //没有code，则尝试去取uid
                if (string.IsNullOrEmpty(auth_code))
                {
                    openid = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
                    //如果没有openid，则向支付中心取支付账号信息
                    if (string.IsNullOrEmpty(openid))
                    {
                        var url = await GetAliTokenUrl(id);
                        if (!string.IsNullOrEmpty(url))
                            return Redirect(url);
                        else
                        {
                            ViewBag.HasError = true;
                            ViewBag.ErrorMsg = "获取账号信息失败";
                        }
                    }
                }
                else
                {
                    //有code的情况，可以直接调用接口取到uid
                    openid = await GetAliUidByCode(auth_code, id);
                    if (!string.IsNullOrEmpty(openid))
                    {
                        SiteCommon.SetCookie(SiteCommon.Cookie_WxAuthID, openid);
                    }
                    else
                    {
                        ViewBag.HasError = true;
                        ViewBag.ErrorMsg = "获取支付宝用户ID失败";
                    }
                }
            }
            ViewBag.MallId = MallID;
            ViewBag.Openid = openid;
            ViewBag.Id = id;
            ViewBag.OrderUrl = orderurl;
            ViewBag.ChannelId = channelId;
            return View();
        }



        #region 支付宝私有方法

        private async Task<string> GetAliTokenUrl(string id)
        {
            try
            {
                var response = await PayService.Instance.GetPayAccountAsync(new PayAccountRequest
                {
                    OrderNo = id,
                    Channel = (int)PayChannel.AliJsPay
                });
                //取到账号后，跳转支付宝页面获取code
                if (response.Code == 1)
                {
                    var account = response.Data;
                    if (!string.IsNullOrWhiteSpace(account.AppId))
                    {
                        var url = HttpUtility.UrlEncode(Request.GetAbsoluteUri());
                        var aliUrl = $"https://openauth.alipay.com/oauth2/publicAppAuthorize.htm?app_id={account.AppId.Trim()}&scope=auth_base&redirect_uri={url}";
                        return aliUrl;
                    }
                }
            }
            catch (Exception)
            {
                //
            }
            return "";
        }

        private async Task<string> GetAliUidByCode(string code, string id)
        {
            try
            {
                var response = await PayCenter.Client.PayService.Instance.GetAliOpenIdAsync(new AliUidRequest
                {
                    Code = code,
                    OrderNo = id,
                });
                if (response.Code == 1)
                {
                    return response.Data;
                }
            }
            catch (Exception ex)
            {
                //
            }
            return "";
        }


        #endregion

        #region 私有方法


        /// <summary>
        /// 获取用户OpenId
        /// </summary>
        /// <param name="code"></param>
        /// <param name="account"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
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


        #endregion


    }
}