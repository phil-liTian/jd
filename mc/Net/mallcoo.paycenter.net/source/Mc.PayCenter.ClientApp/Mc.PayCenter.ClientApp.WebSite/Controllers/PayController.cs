using Mc.Mall.Enum;
using Mc.Mobile.WebSite.Util;
using Mc.PayCenter.Client;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using Microsoft.AspNetCore.Mvc;
using System.Web;

namespace Mc.PayCenter.ClientApp.WebSite.Controllers
{
    public class PayController : BaseController
    {
        // GET: Pay
        public ActionResult Index(string id)
        {
            var url = Url.RelativeAction("PayOrder", "Pay", Request);
            return Redirect($"{url}?id={id}");
            //return View();
        }

        public ActionResult PayOrder(string id)
        {
            ViewBag.NeedLogin = 1;
            ViewBag.Title = "支付订单";
            return View();
        }
        public ActionResult PayOrderNoLogin(string id)
        {
            ViewBag.NeedLogin = 0;
            ViewBag.Title = "支付订单";
            return View("PayOrder");
        }

        public ActionResult RefundDetail(string id)
        {
            ViewBag.Title = "退单详情";
            return View();
        }

        public async Task<ActionResult> AliJsPay(string id, string orderurl = "", string auth_code = "")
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
            return View();
        }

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
    }
}