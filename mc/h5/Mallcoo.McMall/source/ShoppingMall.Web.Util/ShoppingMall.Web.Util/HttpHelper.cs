using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util
{
    /// <summary>
    /// 单例模式
    /// </summary>
    public static class HttpHelper
    {

        private static HttpClient _httpClient = null;

        private static readonly object LockObj = new object();
        public static HttpClient GetInstance()
        {
            if (_httpClient == null)
            {
                lock (LockObj)
                {
                    _httpClient = new HttpClient();
                   
                }
            }
            return _httpClient;
        }


        public static async Task<string> PostAsync(string requestUrl, string requestJson, string contentType = "application/json")//post异步请求方法
        {
            _httpClient = GetInstance();
            if (requestUrl.StartsWith("https")) {
                //安全协议
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                //证书问题
                ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
            }
            HttpContent stringContent = new StringContent(requestJson, Encoding.UTF8, contentType);
            HttpResponseMessage res = await _httpClient.PostAsync(requestUrl, stringContent);
            //设置响应体格式
            res.Content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
            if (res.StatusCode == HttpStatusCode.OK)
            {
                return res.Content.ReadAsStringAsync().Result;
            }
            return "";
        }

        public static async Task<string> PostAsync(string requestUrl, string requestJson, Dictionary<string, string> headerDict, string contentType = "application/json") {
            _httpClient = GetInstance();
            if (requestUrl.StartsWith("https"))
            {
                //安全协议
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                //证书问题
                ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
            }
            using (HttpRequestMessage httpRequest = new HttpRequestMessage())
            {
                httpRequest.Method = HttpMethod.Post;
                httpRequest.RequestUri = new Uri(requestUrl);
                if (headerDict != null && headerDict.Count > 0)
                {
                    foreach (var item in headerDict)
                    {
                        httpRequest.Headers.Add(item.Key, item.Value);
                    }
                }
                
                httpRequest.Content = new StringContent(requestJson, Encoding.UTF8, contentType);
                httpRequest.Content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                var response = await _httpClient.SendAsync(httpRequest).ConfigureAwait(false);

                //设置响应体格式
                response.Content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                return await response.Content.ReadAsStringAsync();
            }
        }

        /// <summary>
        /// get方式 有超时时间
        /// </summary>
        /// <param name="requestUrl"></param>
        /// <param name="headerDic"></param>
        /// <param name="timeOut">秒</param>
        /// <returns></returns>
        public static async Task<string> GetAsync(string requestUrl,  Dictionary<string, string> headerDic,int timeOut) {
            _httpClient = GetInstance();
            if (requestUrl.StartsWith("https"))
            {
                //安全协议
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                //证书问题
                ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
            }
            using (HttpRequestMessage httpRequest = new HttpRequestMessage())
            {
                httpRequest.Method = HttpMethod.Get;
                httpRequest.RequestUri = new Uri(requestUrl);
                if (headerDic != null && headerDic.Count > 0)
                {
                    foreach (var item in headerDic)
                    {
                        httpRequest.Headers.Add(item.Key, item.Value);
                    }
                }
                var cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeOut));
                var response = await _httpClient.SendAsync(httpRequest,cts.Token).ConfigureAwait(false);
                return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            }
        }

    }
}
