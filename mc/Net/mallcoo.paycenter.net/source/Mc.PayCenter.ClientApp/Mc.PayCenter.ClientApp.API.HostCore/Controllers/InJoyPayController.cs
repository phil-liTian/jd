using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 卓悦汇支付
    /// </summary>
    public class InJoyPayController : BaseCallBackController
    {
        Log _log;
        public InJoyPayController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services):base(_services)
        {
            _log = new Log(nameof(InJoyPayController));

        }


        /// <summary>
        /// 卓悦汇微信小程序异步通知
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> WxMinCallBack(string id,string version)
        {
            string str = Request.QueryString.Value.Substring(1);
            _log.Info($"{PayChannel.InJoyWxMinPay}支付回调字符串:{str}");
            var result = await CallBackWithNotifyIdAndVersion(PayChannel.InJoyWxMinPay, str, id, version);
            return GetResponse(result, "text/plain");
        }
    }
}
