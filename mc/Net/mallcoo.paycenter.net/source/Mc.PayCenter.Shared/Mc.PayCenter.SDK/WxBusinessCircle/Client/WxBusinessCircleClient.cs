using Mc.PayCenter.Entity;
using Mc.PayCenter.SDK.WxBusinessPay.Response;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCircle
{
    /// <summary>
    /// 微信商圈请求客户端
    /// </summary>
    public class WxBusinessCircleClient
    {
        protected static Log _log = new Log("WxBusinessCircleClient");

        // 使用单例 HttpClient 避免端口耗尽和频繁创建开销
        private static readonly HttpClient _httpClient;

        static WxBusinessCircleClient()
        {
            _httpClient = new HttpClient(new WxBusinessCircleHttpHandler())
            {
                Timeout = TimeSpan.FromSeconds(3)
            };
        }

        /// <summary>
        /// 执行Get请求
        /// </summary>
        /// <typeparam name="TResponse"></typeparam>
        /// <param name="url"></param>
        /// <param name="requestParams"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<TResponse> GetAsync<TResponse>(string url, string requestParams, WxMallOfflinePayAccount account) where TResponse : WxBusinessCircleBaseResult
        {
            _log.Info("WxBusinessCircleClient.GetAsync请求路径:{0}", url);
            string requestUrl = url;
            if (!string.IsNullOrEmpty(requestParams))
            {
                requestUrl = requestUrl + requestParams;
            }
            var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
            request.Options.Set(WxBusinessCircleHttpHandler.AccountOptionsKey, account);
            var response = await _httpClient.SendAsync(request);
            var responseData = await response.Content.ReadAsStringAsync();
            _log.Info("WxBusinessCircleClient.GetAsync返回结果{0}", responseData);
            var result = JsonConvert.DeserializeObject<TResponse>(responseData);
            return result;
        }

        /// <summary>
        /// 执行Post请求
        /// </summary>
        /// <typeparam name="TRequest"></typeparam>
        /// <typeparam name="TResponse"></typeparam>
        /// <param name="url"></param>
        /// <param name="request"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<TResponse> PostAsync<TRequest, TResponse>(string url, TRequest request, WxMallOfflinePayAccount account) where TResponse : WxBusinessCircleBaseResult
        {
            _log.Info("WxBusinessCircleClient.PostAsync原始参数:{0}{1}", request.GetType().Name, JsonConvert.SerializeObject(request));
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, url);
            string body = JsonConvert.SerializeObject(request);
            var content = new StringContent(body, Encoding.UTF8, "application/json");
            requestMessage.Content = content;
            requestMessage.Options.Set(WxBusinessCircleHttpHandler.AccountOptionsKey, account);
            _log.Info("WxBusinessCircleClient.PostAsync请求参数{0}", body);
            var response = await _httpClient.SendAsync(requestMessage);
            var responseData = await response.Content.ReadAsStringAsync();
            _log.Info("WxBusinessCircleClient返回结果:{0}", responseData);
            var result = Newtonsoft.Json.JsonConvert.DeserializeObject<TResponse>(responseData);
            return result;
        }

        /// <summary>
        /// post提交无返回结果
        /// </summary>
        /// <typeparam name="TRequest"></typeparam>
        /// <typeparam name="TResponse"></typeparam>
        /// <param name="url"></param>
        /// <param name="request"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<TResponse> PostWithNoContentAsync<TRequest, TResponse>(string url, TRequest request, WxMallOfflinePayAccount account) where TResponse : WxBusinessCircleBaseResult
        {
            _log.Info("WxBusinessCircleClient.PostAsync原始参数:{0}{1}", request.GetType().Name, JsonConvert.SerializeObject(request));
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, url);
            string body = JsonConvert.SerializeObject(request);
            var content = new StringContent(body, Encoding.UTF8, "application/json");
            requestMessage.Content = content;
            requestMessage.Options.Set(WxBusinessCircleHttpHandler.AccountOptionsKey, account);
            _log.Info("WxBusinessCircleClient.PostAsync请求参数{0}", body);
            var response = await _httpClient.SendAsync(requestMessage);
            var responseData = await response.Content.ReadAsStringAsync();
            _log.Info("WxBusinessCircleClient返回结果:{0}", responseData ?? "空，成功");
            if (response.StatusCode == HttpStatusCode.NoContent && string.IsNullOrEmpty(responseData))
            {
                _log.Info("同步停车状态执行结果为Null，成功");
                return null;
            }
            else
            {
                var result = Newtonsoft.Json.JsonConvert.DeserializeObject<TResponse>(responseData);
                return result;
            }
        }
    }
}
