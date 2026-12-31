using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 招行一网通回调
    /// </summary>
    public class CmbPayController : BaseCallBackController
    {
        private readonly PayApplication _app;
        public CmbPayController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            _app = ObjectFactory.GetInstance<PayApplication>(_services);
        }
        /// <summary>
        /// 支付回调
        /// </summary>
        /// <returns></returns>
        public async Task<string> CallBack()
        {
            return await base.CallBack(PayChannel.CmbPay);
        }

        /// <summary>
        /// 签名回调
        /// </summary>
        /// <returns></returns>
        public async Task<string> SignCallBack()
        {

            string notify = string.Empty;

            Request.Body.Seek(0, 0);
            var readStream = Request.Body;
            using (var sr = new StreamReader(readStream))
            {
                notify = await sr.ReadToEndAsync();
            }
            //string notify = await Request.Content.ReadAsStringAsync();
            var _log = new Log(nameof(CmbPayController));
            _log.Info($"签名回调字符串:{notify}");
            var request = new CmbUserSignCallBackRequest()
            {
                NotifyStr = notify
            };
            var result = await _app.CmbSignCallBack(request);
            if (result.Code == 1)
            {
                return result.Data;
            }
            else
            {
                throw new Exception("fail");
            }
        }
        /// <summary>
        /// 退款回调
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<string> RefundCallBack()
        {
            return await RefundCallBack(PayChannel.CmbNoSecPay);
        }

        /// <summary>
        /// 招行无感停车支付回调
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<string> NoSecCallback()
        {
            return await base.CallBack(PayChannel.CmbNoSecPay);
        }
        /// <summary>
        /// 二维码支付回调地址
        /// </summary>
        /// <returns></returns>
        public async Task<string> QRCallBack()
        {
            return await base.CallBack(PayChannel.CmbQRPay);
        }
    }
}
