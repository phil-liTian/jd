using Mc.Park.BaseRepository;
using Mc.Park.Entity;

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty.Util
{

    public class WeiXinV3Util
    {
        public static ParkExternCallRepo parkExternCallRepo = RepositoryContainer.Resolve<ParkExternCallRepo>();

        /// <summary>
        /// Get
        /// </summary>
        /// <typeparam name="TResponse"></typeparam>
        /// <param name="x509"></param>
        /// <param name="url"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        static async Task<TResponse> GetAsync<TResponse>(X509Certificate2 x509, string url, string request = "") where TResponse : ResponseModelV3
        {
            var logCall = new ParkExternCall();
            using (var httpClient = new HttpClient(new WeiXinV3HttpHandler(x509)))
            {
                try
                {
                    string requestUrl = url;

                    if (!string.IsNullOrEmpty(request))
                    {
                        requestUrl = requestUrl + request;
                    }
                    var response = await httpClient.GetAsync(requestUrl);
                    var responseData = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<TResponse>(responseData);
                    return result;
                }
                catch
                {
                }
                finally
                {

                    logCall.MallID = 0;
                    logCall.Method = url;
                    logCall.RequestObjs = new List<string>() { request };
                    logCall.StartTime = DateTime.Now.ToString();
                    await parkExternCallRepo.InsertAsync(logCall);
                }
            }
            return null;
        }

        /// <summary>
        /// post提交
        /// </summary>
        /// <typeparam name="TResponse"></typeparam>
        /// <param name="x509"></param>
        /// <param name="body"></param>
        /// <param name="url"></param>
        /// <param name="isNeedEncrypt"></param>
        /// <param name="platformSeriaNo"></param>
        /// <returns></returns>
        static async Task<TResponse> PostAsync<TResponse>(X509Certificate2 x509, string body, string url, bool isNeedEncrypt = false, string platformSeriaNo = "") where TResponse : ResponseModelV3
        {
            using (var httpClient = new HttpClient(new WeiXinV3HttpHandler(x509, "", isNeedEncrypt, platformSeriaNo)))
            {
                var content = new StringContent(body, Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync(url, content);
                var responseData = await response.Content.ReadAsStringAsync();
                var result = Newtonsoft.Json.JsonConvert.DeserializeObject<TResponse>(responseData);
                return result;
            }
        }


        /// <summary>
        /// post提交无返回结果
        /// </summary>
        /// <typeparam name="TResponse"></typeparam>
        /// <param name="x509"></param>
        /// <param name="body"></param>
        /// <param name="url"></param>
        /// <param name="isNeedEncrypt"></param>
        /// <param name="platformSeriaNo"></param>
        /// <returns></returns>
        static async Task<TResponse> PostWithNoContentAsync<TResponse>(X509Certificate2 x509, string body, string url, bool isNeedEncrypt = false, string platformSeriaNo = "") where TResponse : ResponseModelV3
        {
            using (var httpClient = new HttpClient(new WeiXinV3HttpHandler(x509, "", isNeedEncrypt, platformSeriaNo)))
            {
                var content = new StringContent(body, Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync(url, content);
                var responseData = await response.Content.ReadAsStringAsync();

                if (response.StatusCode == HttpStatusCode.NoContent && string.IsNullOrEmpty(responseData))
                {
                    return default(TResponse);
                }
                else
                {
                    var result = Newtonsoft.Json.JsonConvert.DeserializeObject<TResponse>(responseData);
                    return result;
                }
            }
        }
    }
}
