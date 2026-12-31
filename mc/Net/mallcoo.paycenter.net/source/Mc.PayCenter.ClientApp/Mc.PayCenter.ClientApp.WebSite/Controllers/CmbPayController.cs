using Mc.PayCenter.Client;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 招行一网通C端支付页面
    /// </summary>
    public class CmbPayController : BaseController
    {
        /// <summary>
        /// 招行一网通C端支付页面
        /// </summary>
        /// <param name="id"></param>
        /// <param name="resultUrl"></param>
        /// <returns></returns>
        public async Task<ActionResult> Index(string id, string returnUrl, int channel = (int)PayChannel.CmbPay)
        {
            var request = new PayRequest
            {
                OrderNo = id,
                Channel = channel,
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
                htmlString = new HtmlString(result.Data.CmbParams.SubmitHtml);
                ViewBag.Success = true;
            }
            ViewBag.HtmlString = htmlString;
            return View();
        }
    }
}