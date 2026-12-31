using Mc.PayCenter.Enum;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 云闪付支付
    /// </summary>
    public class YunShanFuPayController: BaseCallBackController
    {

        public YunShanFuPayController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
        }

        [HttpPost]
        public async Task<string> MinCallBack()
        {
            return await CallBack(PayChannel.YunShanFuMinPay);
        }
        [HttpPost]
        public async Task<string> MinRefundCallBack()
        {
            return await RefundCallBack(PayChannel.YunShanFuMinPay);
        }
    }
}
