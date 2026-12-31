using Newtonsoft.Json;
using ShoppingMall.General.Kuaidi100.SDK.Request;
using ShoppingMall.General.Kuaidi100.SDK.Response;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.Kuaidi100.SDK
{
    public static class HttpClientHelper
    {
        /// <summary>
        /// 快递100接口地址
        /// </summary>
        private static readonly string baseUrl = "http://www.kuaidi100.com/";
        /// <summary>
        /// 执行请求
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static IResponse Execute<IResponse>(IRequest request)
        {
            System.Net.WebClient WebClientObj = new System.Net.WebClient();
            System.Collections.Specialized.NameValueCollection PostVars = new System.Collections.Specialized.NameValueCollection();
            PostVars.Add("schema", "json");
            PostVars.Add("param", Newtonsoft.Json.JsonConvert.SerializeObject(request));
            string url = request.GetUrl(baseUrl);
            byte[] byRemoteInfo = WebClientObj.UploadValues(url, "POST", PostVars);
            var response = System.Text.Encoding.UTF8.GetString(byRemoteInfo);
            var result = JsonConvert.DeserializeObject<IResponse>(response, new JsonSerializerSettings()
            {
                NullValueHandling = NullValueHandling.Ignore
            });
            return result;

        }

        /// <summary>
        /// 执行请求
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<List<IResponse>> ExecuteForList<IResponse>(IRequest request)
        {
            string url = request.GetUrl(baseUrl);
            var result =await PostAsync<List<IResponse>>(url, request, "application/x-www-form-urlencoded");
            return result;
        }

        /// <summary>
        /// 快递100默认contentType的方式为 application/x-www-form-urlencoded
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="url"></param>
        /// <param name="postData"></param>
        /// <param name="contentType"></param>
        /// <returns></returns>
        private static async Task<T> PostAsync<T>(string url, object postData, string contentType = "application/x-www-form-urlencoded")
        {
            var data = Encoding.ASCII.GetBytes(ObjectToQuery(postData));
            using (HttpClient http = new HttpClient())
            {
                HttpResponseMessage message = null;
                using (Stream dataStream = new MemoryStream(data ?? new byte[0]))
                {
                    using (HttpContent content = new StreamContent(dataStream))
                    {
                        content.Headers.Add("Content-Type", contentType);
                        var task = http.PostAsync(url, content);
                        message = task.Result;
                    }
                }
                if (message != null && message.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    using (message)
                    {
                        string result = await message.Content.ReadAsStringAsync();
                        return JsonConvert.DeserializeObject<T>(result);
                    }
                }
            }
            return default(T);
        }

        private static string ObjectToQuery<T>(T obj)
        {
            if (obj == null)
            {
                return "";
            }
            var properties = obj.GetType().GetProperties();
            var list = new List<string>();
            foreach (var item in properties)
            {
                var proValue = item.GetValue(obj, null);
                if ((proValue != null && !string.IsNullOrEmpty(proValue.ToString())))
                {
                    var value = proValue != null ? proValue.ToString() : "";
                    value = value.Replace("+", "%20");
                    var filedName = item.Name;
                    list.Add(filedName + "=" + value);
                }
            }
            return string.Join("&", list);
        }
    }
}
