using Mc.PayCenter.Entity.Apply;
using Mc.PayCenter.SDK.Apply.WxBusinessCircleApply;
using Mc.PayCenter.SDK.WxBusinessCircleApply;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.Apply
{
    /// <summary>
    /// 微信商圈收付通进件请求客户端
    /// </summary>
    public class WxBusinessCircleApplyClient
    {
        protected static Log _log = new Log("WxBusinessCircleApplyClient");

        /// <summary>
        /// 执行Get请求
        /// </summary>
        /// <typeparam name="TResponse"></typeparam>
        /// <param name="url"></param>
        /// <param name="requestParams"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<TResponse> GetAsync<TResponse>(string url, string requestParams, WxBusinessApplyAccount account, bool isNeedEncrypt=false) where TResponse : WxBusinessCircleApplyBaseResult
        {
            _log.Info("商圈收付通进件.GetAsync请求路径:{0}", url);
            using (var httpClient = new HttpClient(new WxBusinessCircleApplyHttpHandler(account,"",isNeedEncrypt)))
            {
                string requestUrl = url;

                if (!string.IsNullOrEmpty(requestParams))
                {
                    requestUrl = requestUrl + requestParams;
                }
                var response = await httpClient.GetAsync(requestUrl);
                var responseData = await response.Content.ReadAsStringAsync();
                _log.Info("商圈收付通进件.GetAsync返回结果{0}", responseData);
                var result = JsonConvert.DeserializeObject<TResponse>(responseData);
                return result;
            }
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
        public static async Task<TResponse> PostAsync<TRequest, TResponse>(string url, TRequest request, WxBusinessApplyAccount account, bool isNeedEncrypt = false) where TResponse : WxBusinessCircleApplyBaseResult
        {
            _log.Info("商圈收付通进件.PostAsync原始参数:{0}{1}", url, JsonConvert.SerializeObject(request));
            using (var httpClient = new HttpClient(new WxBusinessCircleApplyHttpHandler(account,"",isNeedEncrypt)))
            {
                string body = JsonConvert.SerializeObject(request);
                var content = new StringContent(body, Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync(url, content);
                var responseData = await response.Content.ReadAsStringAsync();
                _log.Info("商圈收付通进件.PostAsync返回结果:{0}", responseData);
                var result = Newtonsoft.Json.JsonConvert.DeserializeObject<TResponse>(responseData);
                return result;
            }
        }
        /// <summary>
        /// post提交无返回结果
        /// </summary>
        /// <typeparam name="TRequest"></typeparam>
        /// <typeparam name="TResponse"></typeparam>
        /// <param name="url"></param>
        /// <param name="request"></param>
        /// <param name="account"></param>
        /// <param name="isNeedEncrypt"></param>
        /// <returns></returns>
        public static async Task<TResponse> PostWithNoContentAsync<TResponse>(string url, string body, WxBusinessApplyAccount account, bool isNeedEncrypt = false) where TResponse : WxBusinessCircleApplyBaseResult
        {
            _log.Info("商圈收付通进件.PostAsync原始参数:{0}{1}", url, body);
            using (var httpClient = new HttpClient(new WxBusinessCircleApplyHttpHandler(account,"", isNeedEncrypt)))
            {
                var content = new StringContent(body, Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync(url, content);
                var responseData = await response.Content.ReadAsStringAsync();

                if (response.StatusCode == HttpStatusCode.NoContent && string.IsNullOrEmpty(responseData))
                {
                    return null;
                }
                else
                {
                    _log.Info("商圈收付通进件.PostAsync返回结果:{0}", responseData);
                    var result = Newtonsoft.Json.JsonConvert.DeserializeObject<TResponse>(responseData);
                    return result;
                }
            }
        }
    }
}
