using Mc.PayCenter.Client;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 江苏银行一码付
    /// </summary>
    public class JsbPayController: BaseController
    {
        public async Task<ActionResult> Index(string id, string returnUrl)
        {
            var request = new PayRequest
            {
                OrderNo = id,
                Channel = (int)PayChannel.JsbWxPay,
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
                htmlString = new HtmlString(result.Data.JsbPayParams.SubmitHtml);
                ViewBag.Success = true;
            }
            ViewBag.HtmlString = htmlString;

            return View();
        }
    }
}