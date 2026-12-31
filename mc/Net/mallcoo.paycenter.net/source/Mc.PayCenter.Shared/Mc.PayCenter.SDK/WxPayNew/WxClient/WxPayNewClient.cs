using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.SDK.WxPayNew.WxRequest;
using Mc.PayCenter.SDK.WxPayNew.WxResult;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.SDK.WxPayNew.WxClient
{
    /// <summary>
    /// 微信支付客户端 ，本方法直接加入相关日志记录,日志记录记得删除
    /// </summary>
    /// <typeparam name="TRequest"></typeparam>
    /// <typeparam name="TResponse"></typeparam>
    public class WxPayNewClient<TRequest, TResponse>
    {
        protected static Log _log = new Log("WxPayNewClient");

        /// <summary>
        /// 执行请求
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static async Task<TResponse> PostAsync(TRequest request, WxPayNewAccount account, string url, bool _isNeedEncrypt = false)
        {
            _log.Info("WxPayNewClient.PostAsync:{0}{1}", request.GetType().Name, JsonConvert.SerializeObject(request));
            using (var httpClient = new HttpClient(new WxPayNewHttpHandler(account, _isNeedEncrypt)))
            {
                var jSetting = new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore };
                var body = JsonConvert.SerializeObject(request, Formatting.Indented, jSetting);
                var content = new StringContent(body, Encoding.UTF8, "application/json");
                _log.Info("{0}", content);
                var response = await httpClient.PostAsync(url, content);
                var responseData = await response.Content.ReadAsStringAsync();
                _log.Info("{0}", responseData);
                var result = Newtonsoft.Json.JsonConvert.DeserializeObject<TResponse>(responseData);
                return result;
            }
        }

        /// <summary>
        /// 执行请求
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static async Task<TResponse> GetAsync(string requestParams, WxPayNewAccount account, string url)
        {
            _log.Info("WxPayNewClient.GetAsync:{0}", url);
            using (var httpClient = new HttpClient(new WxPayNewHttpHandler(account)))
            {
                string requestUrl = url;
                if (!string.IsNullOrEmpty(requestParams))
                {
                    requestUrl = requestUrl + requestParams;
                }
                var response = await httpClient.GetAsync(requestUrl);
                var responseData = await response.Content.ReadAsStringAsync();
                _log.Info("{0}", responseData);
                var result = JsonConvert.DeserializeObject<TResponse>(responseData);
                return result;
            }
        }

        /// <summary>
        /// 执行返回字符串请求
        /// </summary>
        /// <param name="requestParams"></param>
        /// <param name="account"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public static async Task<string> GetDownLoadStringAsync(string requestParams, WxPayNewAccount account, string url)
        {
            _log.Info("WxPayNewClient.GetAsync:{0}", url);
            using (var httpClient = new HttpClient(new WxPayNewHttpHandler(account)))
            {
                string requestUrl = url;
                if (!string.IsNullOrEmpty(requestParams))
                {
                    requestUrl = requestUrl + requestParams;
                }
                var response = await httpClient.GetAsync(requestUrl);
                var responseData = await response.Content.ReadAsStringAsync();
                return responseData;
            }
        }
        /// <summary>
        /// 执行返回二进制请求
        /// </summary>
        /// <param name="requestParams"></param>
        /// <param name="account"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public static async Task<byte[]> GetDownLoadByteAsync(string requestParams, WxPayNewAccount account, string url)
        {
            _log.Info("WxPayNewClient.GetAsync:{0}", url);
            using (var httpClient = new HttpClient(new WxPayNewHttpHandler(account)))
            {
                string requestUrl = url;
                if (!string.IsNullOrEmpty(requestParams))
                {
                    requestUrl = requestUrl + requestParams;
                }
                var response = await httpClient.GetAsync(requestUrl);
                var responseData = await response.Content.ReadAsByteArrayAsync();
                return responseData;
            }
        }
    }
}
