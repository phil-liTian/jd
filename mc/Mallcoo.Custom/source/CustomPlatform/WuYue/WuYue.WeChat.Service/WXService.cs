using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using WuYue.WeChat.ContractModel.WeChat;

namespace WuYue.WeChat.Service
{
    public static class WXService
    {
        private static string WeChatAPIUrl = "https://api.weixin.qq.com/";
        public async static Task<Tuple<string, string>> GetAccessToken(string appId, string appSecret)
        {
            var request = new AccessTokenRequest();
            request.AppID = appId;
            request.AppSecret = appSecret;
            var response = await WXAPI<AccessTokenResponse, AccessTokenRequest>(request, "get");
            if (response.errcode != 0)
            {
                return new Tuple<string, string>("", response.errmsg);
            }
            return new Tuple<string, string>(response.access_token, "");
        }


        public async static Task<TResponse> WXAPI<TResponse, TRequest>(TRequest request, string method = "post")
            where TRequest : BaseWeChatRequest
            where TResponse : BaseWeChatResponse
        {
            string res = "";
            switch (method)
            {
                case "get":
                    //转换URL参数
                    res = await GetAsync(WeChatAPIUrl + request.Action + string.Join("&", request.UrlParams.Select(o => $"{o.Key}={o.Value}")));
                    break;
                case "post":
                    res = await PostAsync(WeChatAPIUrl + request.Action + request.AccessToken, JsonConvert.SerializeObject(request));
                    break;
            }
            return JsonConvert.DeserializeObject<TResponse>(res);
            //#endif
        }
        #region Basic
        /// <summary>
        /// Post提交[异步]
        /// </summary>
        /// <param name="url">地址</param>
        /// <param name="JsonData">待传输的数据（JSON类型的字符串）</param>
        /// <returns></returns>
        public async static Task<string> PostAsync(string url, string JsonData)
        {
            ////设置HttpClientHandler的AutomaticDecompression
            ////var handler = new HttpClientHandler() { AutomaticDecompression = DecompressionMethods.GZip };
            var handler = new HttpClientHandler();
            using (var http = new HttpClient(handler))
            {
                var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
                var response = await http.PostAsync(url, content);
                //确保HTTP成功状态值
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadAsStringAsync();
                return result;
            }
        }

        /// <summary>
        /// Get请求[异步]
        /// </summary>
        /// <param name="url">地址</param>
        /// <param name="JsonData">待传输的数据（JSON类型的字符串）</param>
        /// <returns></returns>
        public async static Task<string> GetAsync(string url)
        {
            ////设置HttpClientHandler的AutomaticDecompression
            ////var handler = new HttpClientHandler() { AutomaticDecompression = DecompressionMethods.GZip };
            var handler = new HttpClientHandler();
            using (var http = new HttpClient(handler))
            {
                var response = await http.GetAsync(url);
                //确保HTTP成功状态值
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadAsStringAsync();
                return result;
            }
        }

        #endregion
    }
}
