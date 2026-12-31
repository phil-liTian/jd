using Mc.PayCenter.ClientApp.API.ContractModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.PayCenter.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 京东聚合支付回调
    /// </summary>
    public class JdaPayController : BaseCallBackController
    {
        private Log _log;

        static PayApplication _app;
        public JdaPayController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            _app = ObjectFactory.GetInstance<PayApplication>(_services);
        }

        #region 支付回调

        /// <summary>
        /// 京东聚合白条支付
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<string> JdaWhiteBillPayCallBack()
        {
            return await JdaCallBack(PayChannel.JdaWhiteBill);
        }

        /// <summary>
        /// 京东聚合微信支付
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<string> JdaWxPayCallBack()
        {
            return await JdaCallBack(PayChannel.JdaWxPay);
        }

        /// <summary>
        /// 京东聚合支付宝支付
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<string> JdaAliPayCallBack()
        {
            return await JdaCallBack(PayChannel.JdaAliPay);
        }

        #endregion

        #region 退款回调

        /// <summary>
        /// 京东聚合白条退款回调
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<string> JdaWhiteBillRefundCallBack(string orderId)
        {
            return await base.RefundCallBack(PayChannel.JdaWhiteBill, orderId);
        }

        /// <summary>
        /// 京东聚合微信退款回调
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<string> JdaWxPayRefundCallBack(string orderId)
        {
            return await base.RefundCallBack(PayChannel.JdaWxPay, orderId);
        }

        /// <summary>
        /// 京东聚合支付宝退款回调
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<string> JdaAliPayRefundCallBack(string orderId)
        {
            return await base.RefundCallBack(PayChannel.JdaAliPay, orderId);
        }

        #endregion

        #region 私有方法

        /// <summary>
        /// 支付回调
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        [HttpPost]
        private async Task<string> JdaCallBack(PayChannel channel)
        {
            string str = string.Empty;
            Request.Body.Seek(0, 0);
            var readStream = Request.Body;
            using (var sr = new StreamReader(readStream))
            {
                str = await sr.ReadToEndAsync();
            }
            string headers = JsonConvert.SerializeObject(Request.Headers);
            _log.Info($"{channel}headers:{headers}");
            _log.Info($"{channel}支付回调字符串:{str}");
            string token = Request.Headers?["token"].FirstOrDefault()??"";
            string accessKey = Request.Headers?["accessKey"].FirstOrDefault() ?? "";
            string timestamp = Request.Headers?["timestamp"].FirstOrDefault() ?? "";
            string content = $"{token}##secretKey={accessKey}&timestamp={timestamp}&path=/v3/order/query&body={str}";
            var request = new CallBackRequestModel
            {
                Channel = (int)channel,
                NotifyStr = content,
            };
            var result = await _app.PayCallBack(request);
            _log.Info($"返回给第三方字符串:{result.Code},{result.Data},{result.Message}");
            if (result.Code == 1)
            {
                return result.Data;
            }
            _log.Info($"回调失败:{result.Message}");
            return "fail";
        }

        /// <summary>
        /// 退款回调
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<string> JdaRefundCallBack(PayChannel payChannel, string orderId)
        {
            return await base.RefundCallBack(payChannel, orderId);
        }

        #endregion



    }
}
