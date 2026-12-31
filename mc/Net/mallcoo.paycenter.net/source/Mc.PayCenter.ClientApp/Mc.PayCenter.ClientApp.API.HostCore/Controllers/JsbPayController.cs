using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 江苏银行一码付
    /// </summary>
    public class JsbPayController: BaseCallBackController
    {
        private readonly PayApplication app;

        public JsbPayController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            app = ObjectFactory.GetInstance<PayApplication>(_services);
        }

        /// <summary>
        /// 支付回调
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<string> CallBack(string id)
        {
            var data = id.Split('_');
            var orderId = data[0];
            var accountVersion = data[1];

            return await base.CallBack(PayChannel.JsbWxPay, orderId, accountVersion);
        }
    }
}
