using Mc.PayCenter.ClientApp.API.ContractModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.PayCenter.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 京东白条分期相关api接口，此方法将迁移到jdaPayController中
    /// </summary>
    public class JdWhiteBillPayController : BaseCallBackController
    {
        Log _log;

        private readonly PayApplication app;

        public JdWhiteBillPayController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            _log = new Log(nameof(BaseCallBackController));
            app = ObjectFactory.GetInstance<PayApplication>(_services);
        }
        /// <summary>
        /// 支付回调
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<string> CallBack()
        {
            PayChannel channel = PayChannel.JdaWhiteBill;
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
            string token = Request.Headers["token"].FirstOrDefault();
            string accessKey = Request.Headers?["accessKey"].FirstOrDefault()??"";
            string timestamp = Request.Headers?["timestamp"].FirstOrDefault()??"";
            string content = $"{token}##secretKey={accessKey}&timestamp={timestamp}&path=/v3/order/query&body={str}";
            var request = new CallBackRequestModel
            {
                Channel = (int)channel,
                NotifyStr = content,
            };
            var result = await app.PayCallBack(request);
            _log.Info($"返回给第三方字符串:{result.Code},{result.Data},{result.Message}");
            if (result.Code == 1)
                return result.Data;
            _log.Info($"回调失败:{result.Message}");
            if (channel != PayChannel.UnionPay)
            {
                return "fail";
            }
            throw new Exception("fail");
        }

        /// <summary>
        /// 退款回调
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<string> RefundCallBack(string orderId)
        {
            return await base.RefundCallBack(PayChannel.JdaWhiteBill, orderId);
        }
    }
}
