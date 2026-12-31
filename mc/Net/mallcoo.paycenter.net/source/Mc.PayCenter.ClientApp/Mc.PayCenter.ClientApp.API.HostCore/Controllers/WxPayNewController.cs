using Mc.PayCenter.ClientApp.API.ContractModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Raven.Rpc.Tracing;

namespace Mc.PayCenter.ClientApp.API.HostCore.Controllers
{
    public class WxPayNewController : BaseCallBackController
    {
        private Log _log = new Log(nameof(WxPayNewController));

        private readonly PayApplication app;

        private readonly IHttpContextAccessor _httpContextAccessor;
        public WxPayNewController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services, IHttpContextAccessor httpContextAccessor) : base(_services)
        {
            app = ObjectFactory.GetInstance<PayApplication>(_services);

            _httpContextAccessor = httpContextAccessor;
        }



        /// <summary>
        /// 支付回调
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public async Task<string> CallBack(string sp, string id)
        {
            string str = string.Empty;

            Request.Body.Seek(0, 0);
            var readStream = Request.Body;
            using (var sr = new StreamReader(readStream))
            {
                str = await sr.ReadToEndAsync();
            }
            _log.Info($"{PayChannel.WxPayNew}支付回调字符串:{str}");


            var signatureStr = _httpContextAccessor.HttpContext.Request.Headers.GetValue("Wechatpay-Signature").FirstOrDefault() ?? "";
            var nonceStr = _httpContextAccessor.HttpContext.Request.Headers.GetValue("Wechatpay-Nonce").FirstOrDefault() ?? "";
            var timestampStr = _httpContextAccessor.HttpContext.Request.Headers.GetValue("Wechatpay-Timestamp").FirstOrDefault() ?? "";
            var serialNo = _httpContextAccessor.HttpContext.Request.Headers.GetValue("Wechatpay-Serial").FirstOrDefault() ?? "";


            var request = new CallBackRequestModel
            {
                Channel = (int)PayChannel.WxPayNew,
                NotifyStr = sp + "##" + id + "##" + str + "##" + signatureStr+"##" + nonceStr + "##" + timestampStr + "##" + serialNo,
            };
            var result = await app.PayCallBack(request);
            if (result.Code == 1)
                return result.Data;
            _log.Info($"回调失败:{result.Message}");
            throw new Exception("fail");
        }

        /// <summary>
        /// 商圈收付通支付回调
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public async Task<string> CircleCallBack(string sp, string id)
        {
            string str = string.Empty;
            Request.Body.Seek(0, 0);
            var readStream = Request.Body;
            using (var sr = new StreamReader(readStream))
            {
                str = await sr.ReadToEndAsync();
            }
            _log.Info($"{PayChannel.WxPayNew}支付回调字符串:{str}");

            var signatureStr = _httpContextAccessor.HttpContext.Request.Headers.GetValue("Wechatpay-Signature").FirstOrDefault() ?? "";
            var nonceStr = _httpContextAccessor.HttpContext.Request.Headers.GetValue("Wechatpay-Nonce").FirstOrDefault() ?? "";
            var timestampStr = _httpContextAccessor.HttpContext.Request.Headers.GetValue("Wechatpay-Timestamp").FirstOrDefault() ?? "";
            var serialNo = _httpContextAccessor.HttpContext.Request.Headers.GetValue("Wechatpay-Serial").FirstOrDefault() ?? "";

            var request = new CallBackRequestModel
            {
                Channel = (int)PayChannel.WxBusinessCirclePay,
                NotifyStr = sp + "##" + id + "##" + str + "##" + signatureStr + "##" + nonceStr + "##" + timestampStr + "##" + serialNo,
            };
            var result = await app.PayCallBack(request);
            if (result.Code == 1)
                return result.Data;
            _log.Info($"回调失败:{result.Message}");
            throw new Exception("fail");
        }

        /// <summary>
        /// 支付回调
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public async Task<string> PointCallBack(string id)
        {
            string str = string.Empty;
            Request.Body.Seek(0, 0);
            var readStream = Request.Body;
            using (var sr = new StreamReader(readStream))
            {
                str = await sr.ReadToEndAsync();
            }
            _log.Info($"{PayChannel.WxPointNoSec}支付回调字符串:{str}");


            var signatureStr = _httpContextAccessor.HttpContext.Request.Headers.GetValue("Wechatpay-Signature").FirstOrDefault()??"";
            var nonceStr = _httpContextAccessor.HttpContext.Request.Headers.GetValue("Wechatpay-Nonce").FirstOrDefault()??"";
            var timestampStr = _httpContextAccessor.HttpContext.Request.Headers.GetValue("Wechatpay-Timestamp").FirstOrDefault()??"";
            var serialNo= _httpContextAccessor.HttpContext.Request.Headers.GetValue("Wechatpay-Serial").FirstOrDefault() ?? "";

            _log.Info($"{PayChannel.WxPointNoSec}支付回调签名字符串:{signatureStr}");
            _log.Info($"{PayChannel.WxPointNoSec}支付回调随机字符串:{nonceStr}");
            _log.Info($"{PayChannel.WxPointNoSec}支付回调时间戳:{timestampStr}");
            _log.Info($"{PayChannel.WxPointNoSec}支付回调证书序列号:{serialNo}");

            var request = new CallBackRequestModel
            {
                Channel = (int)PayChannel.WxPointNoSec,
                NotifyStr = id + "##" + str + "##" + signatureStr + "##" + nonceStr + "##" + timestampStr + "##" + serialNo,
            };
            var result = await app.PayCallBack(request);
            if (result.Code == 1)
                return result.Data;
            _log.Info($"回调失败:{result.Message}");
            throw new Exception("fail");
        }
    }
}
