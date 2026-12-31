using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.AllInPay
{
    /// <summary>
    /// 微信支付客户端 ，本方法直接加入相关日志记录,日志记录记得删除
    /// </summary>
    /// <typeparam name="TRequest"></typeparam>
    /// <typeparam name="TResponse"></typeparam>
    public class AllInPayClient<TRequest, TResponse>
    {
        protected static Log _log = new Log("AllInPayClient");

        /// <summary>
        /// 执行请求
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static async Task<TResponse> PostAsync(TRequest request, AllInPayAccount account, string url)
        {
            _log.Info("AllInPayClient.PostAsync:{0}{1}", request.GetType().Name, url);
            using (var httpClient = new HttpClient(new AlllnPayHttpHandler(account)))
            {
                string body = JsonConvert.SerializeObject(request);
                var content = new StringContent(body, Encoding.UTF8, "application/json");
                _log.Info("AllInPayClient.Request:{0}", body);
                var response = await httpClient.PostAsync(url, content);
                var responseData = await response.Content.ReadAsStringAsync();
                _log.Info("AllInPayClient.Result:{0}", responseData);
                var result = Newtonsoft.Json.JsonConvert.DeserializeObject<TResponse>(responseData);
                return result;
            }
        }
    }

       
}
