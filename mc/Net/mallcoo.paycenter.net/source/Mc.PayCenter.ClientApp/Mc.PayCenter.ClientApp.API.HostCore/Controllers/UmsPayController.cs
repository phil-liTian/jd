using Mc.PayCenter.Enum;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ClientApp.API.HostCore.Controllers
{
    public class UmsPayController:BaseCallBackController
    {

        public UmsPayController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
        }

        [HttpPost]
        public async Task<string> CallBack()
        {
            return await CallBack(PayChannel.UmsWxPay);
        }

        [HttpPost]
        public async Task<string> MinCallBack()
        {
            var result = await CallBack(PayChannel.UmsMinPay);
            return result;
        }
        /// <summary>
        /// 全民付小程序支付回调
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<string> QmfMinCallBack()
        {
            var result = await CallBack(PayChannel.QmfMinPay);
            return result;
        }

        /// <summary>
        /// 全民付微信公众号支付回调
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<string> QmfWxCallBack()
        {
            var result = await CallBack(PayChannel.QmfWxPay);
            return result;
        }
    }
}
