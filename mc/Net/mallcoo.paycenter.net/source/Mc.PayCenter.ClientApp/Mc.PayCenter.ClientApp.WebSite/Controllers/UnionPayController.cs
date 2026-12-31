using Mc.PayCenter.Client;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ClientApp.WebSite.Controllers
{
    public class UnionPayController : BaseController
    {
        // GET: UnionPay
        public async Task<ActionResult> Index(string id)
        {
            var response = await PayService.Instance.PayInvokeAsync(new PayRequest { OrderNo = id, Channel = (int)PayChannel.UnionPay });
            HtmlString html=new HtmlString("");
            var success=false;
            if (response.Code != 1)
                ViewBag.Message = response.Message.Replace("\r\n","");
            else
            {
                html = new HtmlString(response.Data.UnionParams.SubmitHtml);
                success = true;
            }
            ViewBag.Html = html;
            ViewBag.Success = success;
            return View();
        }
    }
}