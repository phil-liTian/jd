using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 支付宝回调接口
    /// </summary>
    public class AlipayController : BaseCallBackController
    {
        private Log _log = new Log(nameof(AlipayController));

        public AlipayController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
        }


        [HttpPost]
        public async Task<IActionResult> WapCallBack()
        {
            var result= await CallBack(PayChannel.AliWapPay);
            return GetResponse(result, "text/plain");
        }
        [HttpPost]
        public async Task<IActionResult> AppCallBack()
        {
            var result = await CallBack(PayChannel.AliAppPay);
            return GetResponse(result, "text/plain");
        }
        [HttpPost]
        public async Task<IActionResult> WapCallBackV1()
        {
            var result = await CallBack(PayChannel.AliWapPayV1);
            return GetResponse(result, "text/plain");
        }
        [HttpPost]
        public async Task<IActionResult> AppCallBackV1()
        {
            var result = await CallBack(PayChannel.AliAppPayV1);
            return GetResponse(result, "text/plain");
        }
        [HttpPost]
        public async Task<IActionResult> AliJsCallBack()
        {
            var result = await CallBack(PayChannel.AliJsPay);
            return GetResponse(result, "text/plain");
        }
        /// <summary>
        /// 支付宝小程序支付回调通知
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AliMinCallBack()
        {
            var result = await CallBack(PayChannel.AliMinPay);
            return GetResponse(result, "text/plain");
        }

        /// <summary>
        /// 支付宝免密回调通知
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AliNoSecCallBack()
        {
            var result = await CallBack(PayChannel.AliNoSec);
            return GetResponse(result, "text/plain");
        }
    }
}
