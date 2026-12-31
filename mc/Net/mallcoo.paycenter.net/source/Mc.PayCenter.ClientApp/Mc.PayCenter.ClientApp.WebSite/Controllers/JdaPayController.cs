using Mc.Mobile.WebSite.Util;
using Mc.Mobile.WebSite.Util.Filters;
using Mc.PayCenter.ClientApp.API.ContractModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 京东聚合支付
    /// </summary>
    public class JdaPayController : BaseController
    {
        //京东聚合微信支付
        static string _component_appid = null;
        static readonly Log _log = new Log(nameof(JdaPayController));
        static JdaPayController()
        {
            _component_appid = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["component_appid"];
        }

        /// <summary>
        /// 京东聚合微信支付拉起页面
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <param name="resultUrl"></param>
        /// <param name="returnUrl"></param>
        /// <param name="channel"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        [ThirdPlatformAuthID]
        public ActionResult JdaWxPay(long mallId, string id, string resultUrl, string returnUrl, int channel = (int)PayChannel.JdaWxPay)
        {
            PaySignRequest request = new PaySignRequest
            {
                Id = id,
                MallId = mallId,
                Channel = channel,
                OpenId = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID),
                ResultUrl = resultUrl,
            };
            ViewBag.ReturnUrl = returnUrl;
            _log.Info(request.OpenId);
            return View(request);
        }

        /// <summary>
        /// 京东聚合支付宝支付
        /// </summary>
        /// <param name="id"></param>
        /// <param name="orderurl"></param>
        /// <param name="auth_code"></param>
        /// <returns></returns>
        public async Task<ActionResult> JdaAliPay(string id, string returnUrl, string resultUrl, string auth_code = "")
        {
            string openId = string.Empty;
            //没有code，则尝试去取uid
            if (string.IsNullOrEmpty(auth_code))
            {
                openId = SiteCommon.GetCookie(WebConfig.Cookie_AliOpenID);
                //如果没有openid，则向支付中心取支付账号信息
                if (string.IsNullOrEmpty(openId))
                {
                    var url = await GetAliTokenUrl(id);
                    if (!string.IsNullOrEmpty(url))
                    {
                        return Redirect(url);
                    }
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
                openId = await GetAliUidByCode(auth_code, id);
                if (!string.IsNullOrEmpty(openId))
                {
                    SiteCommon.SetCookie(WebConfig.Cookie_AliOpenID, openId);
                }
                else
                {
                    ViewBag.HasError = true;
                    ViewBag.ErrorMsg = "获取支付宝用户ID失败";
                }
            }

            ViewBag.MallId = MallID;
            ViewBag.Openid = openId;
            ViewBag.Id = id;
            ViewBag.OrderUrl = resultUrl;
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private async Task<string> GetAliTokenUrl(string id)
        {
            try
            {
                var result = await PayCenter.Client.PayService.Instance.GetDefaultAliPayAuthAsync(new GetDefaultAliPayAuthRequest()
                {
                    RedirectUrl = Request.GetAbsoluteUri()
                });
                if (result.Code == 1)
                {
                    return result.Data.AuthUrl;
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
                var response = await PayCenter.Client.PayService.Instance.GetDefaultAliOpenIdAsync(new AliUidRequest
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
    }
}