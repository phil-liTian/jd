using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CmbPay
{
    /// <summary>
    /// 招行一网通网络请求客户端
    /// </summary>
    public class CmbNetClient
    {
        protected static Log _log = new Log("CmbNetClient");

        /// <summary>
        /// 网络请求
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="T1"></typeparam>
        /// <param name="request"></param>
        /// <param name="privateKey"></param>
        /// <param name="requestUrl"></param>
        /// <returns></returns>
        public static async Task<CmbResult<T1>> ExcuteAsync<T, T1>(CmbRequestModel<T> request, string privateKey, string requestUrl, bool fromCalback = true) where T : ICmbRequestData, new()
        {
            request.Sign = CmbPayUtil.MakeSign(request, privateKey);
            var jsonData = CmbDataBuilder.BuildJson(request);
            string requestData = string.Format("jsonRequestData={0}&charset=utf-8", jsonData);
            var response = await HttpUtil.PostAsync(requestData, requestUrl, "application/x-www-form-urlencoded");
            return CmbDataBuilder.ConvertFromJson<CmbResult<T1>>(response, fromCalback);
        }

        /// <summary>
        /// 无感停车支付请求
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="T1"></typeparam>
        /// <param name="request"></param>
        /// <param name="requestUrl"></param>
        /// <param name="fromCalback"></param>
        /// <returns></returns>
        public static async Task<CmbResult<T1>> ExcuteWithNoSecAsync<T, T1>(CmbRequestModel<T> request, string requestUrl, bool fromCalback = true) where T : ICmbRequestData, new()
        {
            var jsonData = CmbDataBuilder.BuildJson(request);
            string requestData = string.Format("jsonRequestData={0}&charset=utf-8", jsonData);
            var response = await HttpUtil.PostAsync(requestData, requestUrl, "application/x-www-form-urlencoded");
            return CmbDataBuilder.ConvertFromJson<CmbResult<T1>>(response, fromCalback);
        }

        /// <summary>
        /// 带有请求头的Post请求
        /// </summary>
        /// <param name="authorization"></param>
        /// <param name="url"></param>
        /// <param name="contentStr"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public static async Task<String> ExcuteAsyncWithTimeOut(string url, string contentStr = "", int timeOut = 10000, string dataType = "application/json")
        {
            System.GC.Collect();//垃圾回收，回收没有正常关闭的http连接
            string result = "";//返回结果

            HttpWebRequest request = null;
            HttpWebResponse response = null;
            Stream reqStream = null;

            try
            {
                /***************************************************************
                * 下面设置HttpWebRequest的相关属性
                * ************************************************************/
                request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.Timeout = timeOut;

                if (url.StartsWith("https", StringComparison.OrdinalIgnoreCase))
                {
                    ServicePointManager.ServerCertificateValidationCallback = RemoteCertificateValidationCallback;
                }
                //设置POST的数据类型和长度
                request.ContentType = dataType;

                byte[] data = System.Text.Encoding.UTF8.GetBytes(contentStr);
                request.ContentLength = data.Length;

                //往服务器写入数据
                reqStream = request.GetRequestStream();
                reqStream.Write(data, 0, data.Length);
                reqStream.Close();
                //获取服务端返回
                response = (HttpWebResponse)(await request.GetResponseAsync());

                //获取服务端返回数据
                StreamReader sr = new StreamReader(response.GetResponseStream(), Encoding.UTF8);
                result = sr.ReadToEnd().Trim();
                sr.Close();
            }

            catch (WebException ex)
            {
                if (ex.Status == WebExceptionStatus.Timeout)
                {
                    throw new WebException("操作超时");
                }
                else
                {
                    _log.Info("招行支付Post异常:{0}", ex);
                    throw new Exception(ex.Message.ToString());
                }
            }
            catch (Exception e)
            {
                _log.Info("招行支付Post异常:{0}", e);
                throw new Exception(e.Message.ToString());
            }
            finally
            {
                //关闭连接和流
                if (response != null)
                {
                    response.Close();
                }
                if (request != null)
                {
                    request.Abort();
                }
            }
            return result;
        }


        /// <summary>
        /// //该方法用于验证服务器证书是否合法，当然可以直接返回true来表示验证永远通过。服务器证书具体内容在参数certificate中。可根据个人需求验证该方法在request.GetResponse()时触发
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="certificate"></param>
        /// <param name="chain"></param>
        /// <param name="sslPolicyErrors"></param>
        /// <returns></returns>
        private static bool RemoteCertificateValidationCallback(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }

    }
}
