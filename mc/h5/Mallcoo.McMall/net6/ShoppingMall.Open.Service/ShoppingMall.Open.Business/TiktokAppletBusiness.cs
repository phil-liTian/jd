using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using ShoppingMall.ContractModel.TiktokApplet.Model;
using ShoppingMall.ContractModel.TiktokApplet.Request;
using ShoppingMall.Open.Business.Model;
using ShoppingMall.Open.Business.Third;
using ShoppingMall.Open.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;


namespace ShoppingMall.Open.Business
{
    /// <summary>
    /// 抖音小程序相关
    /// </summary>
    public class TiktokAppletBusiness
    {


        private readonly AppSettings _appSettings;

        private ShoppingServiceClient _shoppingServiceClient;


        private readonly ILogger<TiktokAppletBusiness> _logger;


        private JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore,
            MissingMemberHandling = MissingMemberHandling.Ignore
        };

        public TiktokAppletBusiness(IOptions<AppSettings> appSettings,  ShoppingServiceClient shoppingServiceClient, ILogger<TiktokAppletBusiness> logger)
        {
            this._appSettings = appSettings.Value;
            _shoppingServiceClient = shoppingServiceClient;
            _logger = logger;
        }


        /// <summary>
        /// 商品审核
        /// </summary>
        /// <param name="signature"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TiktokBaseModel<string>> ProductNotify(TiktokProductSyncRequest request, Dictionary<string, string> headerDict)
        {
            _logger.LogInformation($"抖音ProductNotify请求头：{JsonConvert.SerializeObject(headerDict)}");
            var result = await _shoppingServiceClient.TiktokPostSync<string>(ShoppingApiUrl.TiktokApplet_ProductNotify, JsonConvert.SerializeObject(request), headerDict);
            _logger.LogInformation($"抖音ProductNotify：{JsonConvert.SerializeObject(request)}--{JsonConvert.SerializeObject(result)}");
            return result;
        }

        /// <summary>
        /// 预下单节点
        /// </summary>
        /// <param name="signature"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TiktokBaseModel<TiktokPreCreateOrderModel>> PreCreateOrder(TiktokNotifyRequest request, Dictionary<string, string> headerDict)
        {
            _logger.LogInformation($"抖音PreCreateOrder请求头：{JsonConvert.SerializeObject(headerDict)}");
            var result = await _shoppingServiceClient.TiktokPostSync<TiktokPreCreateOrderModel>(ShoppingApiUrl.TiktokApplet_PreCreateOrder, JsonConvert.SerializeObject(request), headerDict);
            _logger.LogInformation($"抖音PreCreateOrder：{JsonConvert.SerializeObject(request)}--{JsonConvert.SerializeObject(result)}");
            return result;
        }

        /// <summary>
        /// 退款扩展点
        /// </summary>
        /// <param name="signature"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TiktokBaseModel<TiktokRefundCallbackModel>> RefundCallback(TiktokNotifyRequest request, Dictionary<string, string> headerDict)
        {
            _logger.LogInformation($"抖音RefundCallback请求头：{JsonConvert.SerializeObject(headerDict)}");
            var result = await _shoppingServiceClient.TiktokPostSync<TiktokRefundCallbackModel>(ShoppingApiUrl.TiktokApplet_RefundCallback, JsonConvert.SerializeObject(request), headerDict);
            _logger.LogInformation($"抖音RefundCallback：{JsonConvert.SerializeObject(request)}--{JsonConvert.SerializeObject(result)}");
            return result;
        }

        /// <summary>
        /// 支付结果通知
        /// </summary>
        /// <param name="request"></param>
        /// <param name="headerDict"></param>
        /// <returns></returns>
        public async Task<TiktokBaseModel<object>> PayNotify(TiktokNotifyRequest request, Dictionary<string, string> headerDict)
        {
            _logger.LogInformation($"抖音支付通知请求头：{JsonConvert.SerializeObject(headerDict)}");
            var result = await _shoppingServiceClient.TiktokPostSync<object>(ShoppingApiUrl.TiktokApplet_PayNotify, JsonConvert.SerializeObject(request), headerDict);
            _logger.LogInformation($"抖音支付通知：{JsonConvert.SerializeObject(request)}--{JsonConvert.SerializeObject(result)}");
            return result;
        }

        /// <summary>
        /// 退款结果通知
        /// </summary>
        /// <param name="request"></param>
        /// <param name="dictionary"></param>
        /// <returns></returns>
        public async Task<TiktokBaseModel<object>> RefundNotify(TiktokNotifyRequest request, Dictionary<string, string> headerDict)
        {
            _logger.LogInformation($"抖音退款通知请求头：{JsonConvert.SerializeObject(headerDict)}");
            var result = await _shoppingServiceClient.TiktokPostSync<object>(ShoppingApiUrl.TiktokApplet_RefundNotify, JsonConvert.SerializeObject(request), headerDict);
            _logger.LogInformation($"抖音退款通知：{JsonConvert.SerializeObject(request)}--{JsonConvert.SerializeObject(result)}");
            return result;
        }

        /// <summary>
        /// 核销通知
        /// </summary>
        /// <param name="request"></param>
        /// <param name="headerDict"></param>
        /// <returns></returns>
        public async Task<TiktokBaseModel<object>> VerifyNotify(TiktokNotifyRequest request, Dictionary<string, string> headerDict)
        {
            _logger.LogInformation($"抖音核销通知请求头：{JsonConvert.SerializeObject(headerDict)}");
            var result = await _shoppingServiceClient.TiktokPostSync<object>(ShoppingApiUrl.TiktokApplet_VerifyNotify, JsonConvert.SerializeObject(request), headerDict);
            _logger.LogInformation($"抖音核销通知：{JsonConvert.SerializeObject(request)}--{JsonConvert.SerializeObject(result)}");
            return result;
        }

        /// <summary>
        /// 撤销核销通知
        /// </summary>
        /// <param name="request"></param>
        /// <param name="dictionary"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<TiktokBaseModel<object>> VerifyCancelNotify(TiktokNotifyRequest request, Dictionary<string, string> headerDict)
        {
            _logger.LogInformation($"抖音撤销核销通知请求头：{JsonConvert.SerializeObject(headerDict)}");
            var result = await _shoppingServiceClient.TiktokPostSync<object>(ShoppingApiUrl.TiktokApplet_VerifyCancelNotify, JsonConvert.SerializeObject(request), headerDict);
            _logger.LogInformation($"抖音撤销核销通知：{JsonConvert.SerializeObject(request)}--{JsonConvert.SerializeObject(result)}");
            return result;
        }
    }
}
