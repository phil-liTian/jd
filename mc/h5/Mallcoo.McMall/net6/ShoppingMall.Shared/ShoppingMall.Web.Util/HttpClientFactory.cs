using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using Newtonsoft.Json;

namespace ShoppingMall.Web.Util
{
    /// <summary>
    /// HttpClient 封装
    /// </summary>
    public static class HttpClientFactory
    {
        private static HttpClient _httpClient = null;

        static HttpClientFactory()
        {
            _httpClient = new HttpClient();
        }

        /// <summary>
        /// 获取HttpClient
        /// </summary>
        /// <returns></returns>
        public static HttpClient GetHttpClient()
        {
            return _httpClient;
        }


        /// <summary>
        /// get 请求方式
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="client"></param>
        /// <param name="requestUrl"></param>
        /// <returns></returns>
        public async static Task<T> HttpGetAsync<T>(this HttpClient client, string requestUrl, Dictionary<string, string> headerDic=null)
        {
            using (HttpRequestMessage httpRequest=new HttpRequestMessage())
            {
                httpRequest.Method = HttpMethod.Get;
                httpRequest.RequestUri = new Uri(requestUrl);
                if (headerDic!=null && headerDic.Count > 0)
                {
                    foreach (var item in headerDic)
                    {
                        httpRequest.Headers.Add(item.Key, item.Value);
                    }
                }
                var response =await client.SendAsync(httpRequest).ConfigureAwait(false);
                var responseData = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(responseData);
            }
        }

    }
}
