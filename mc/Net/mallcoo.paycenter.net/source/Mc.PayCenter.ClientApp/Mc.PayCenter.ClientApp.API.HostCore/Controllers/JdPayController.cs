using Mc.PayCenter.Enum;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ClientApp.API.HostCore.Controllers
{
    public class JdPayController:BaseCallBackController
    {

        public JdPayController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
        }

        [HttpPost]
        public async Task<string> CallBack(string orderId)
        {
            return await base.CallBack(PayChannel.JdPay, orderId);
        }

        [HttpPost]
        public async Task<string> RefundCallBack(string orderId)
        {
            return await RefundCallBack(PayChannel.JdPay, orderId);
        }
        /// <summary>
        /// 京东无感停车支付回调
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<string> NoSecCallback()
        {
            return await base.CallBack(PayChannel.JdNoSecPay);
        }

        [HttpPost]
        public async Task<string> NoSecRefundCallBack()
        {
            return await RefundCallBack(PayChannel.JdNoSecPay);
        }
    }
}
