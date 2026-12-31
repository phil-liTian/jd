using System.Net;
using System.Net.Http;
using System.Text;

namespace ShoppingMall.Open.Util
{
    public class HttpClientWrapper
    {

        private readonly HttpClient _httpClient;

        public HttpClientWrapper()
        {
            var handler = new HttpClientHandler
            {
                // 设置代理、证书等
            };
            _httpClient = new HttpClient(handler)
            {
                Timeout = TimeSpan.FromMinutes(10)
            };
            
        }

        /// <summary>
        /// 异步方法发送 POST 请求
        /// </summary>
        /// <param name="requestUrl"></param>
        /// <param name="content"></param>
        /// <param name="headerDict"></param>
        /// <returns></returns>
        public async Task<string> PostAsync(string requestUrl, string content, Dictionary<string, string> headerDict = null)
        {

            //if (requestUrl.StartsWith("https:")) {
            //    //安全协议
            //    ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            //    //证书问题
            //    ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
            //}
            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, requestUrl);
            if (headerDict != null)
            {
                foreach (var item in headerDict)
                {
                    httpRequestMessage.Headers.Add(item.Key, item.Value);
                }
            }
            httpRequestMessage.Content = new StringContent(content, Encoding.UTF8, "application/json");
            var response = await _httpClient.SendAsync(httpRequestMessage);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }
}