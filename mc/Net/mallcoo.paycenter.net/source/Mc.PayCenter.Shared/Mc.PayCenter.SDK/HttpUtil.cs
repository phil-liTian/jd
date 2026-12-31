using Mc.PayCenter.Enum;
using Mc.PayCenter.Util.Encrypt;
using Newtonsoft.Json.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Mc.PayCenter.SDK
{
    public static class HttpUtil
    {
        private static HttpClient httpClient = new HttpClient()
        {
            Timeout = TimeSpan.FromMilliseconds(3000)
        };

        private static HttpClient httpClientForOpenId = new HttpClient()
        {
            Timeout = TimeSpan.FromMilliseconds(3000)
        };

        /// <summary>
        /// 获取用户OpenId
        /// </summary>
        /// <param name="openId"></param>
        /// <param name="appId"></param>
        /// <param name="appScecret"></param>
        /// <returns></returns>
        public async static Task<string> GetOpenId(string openId, string appId, string appScecret)
        {
            if (string.IsNullOrEmpty(openId))
            {
                throw new Entity.Exceptions.McPayException(ResponseCode.UnifiedOrderFaild, "必须传入code");
            }
            try
            {
                var url = $"https://api.weixin.qq.com/sns/jscode2session?appid={appId}&secret={appScecret}&js_code={openId}&grant_type=authorization_code";
                var response = await httpClientForOpenId.GetStringAsync(url);
                var obj = JObject.Parse(response);
                if (response.Contains("errmsg"))
                    throw new Exception(obj["errmsg"]?.ToString());
                openId = obj["openid"]?.ToString();
            }
            catch (Exception ex)
            {
                throw new Entity.Exceptions.McPayException(ResponseCode.UnifiedOrderFaild, $"获取openid失败:{ex.Message}");
                //throw new Exception($"获取openid失败:{ex.Message}");
            }
            return openId;

        }

        public static async Task<string> PostAsyncTLS12(string contentStr, string url, string dataType = "text/xml")
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            var content = new StringContent(contentStr, Encoding.UTF8, dataType);
            var resposne = await httpClient.PostAsync(url, content);
            return await resposne.Content.ReadAsStringAsync();
        }

        public static async Task<string> PostAsync(string contentStr, string url, string dataType = "text/xml")
        {
            var content = new StringContent(contentStr, Encoding.UTF8, dataType);
            httpClient.DefaultRequestHeaders.ConnectionClose = true;
            var resposne = await httpClient.PostAsync(url, content);
            return await resposne.Content.ReadAsStringAsync();
        }

        public static async Task<string> CertPostAsync(string contentStr, string url, byte[] certBytes, string pwd, string dataType = "text/xml")
        {
            var handler = new HttpClientHandler();
            X509Certificate2 cert = X509Certificate2Store.GetX509Certificate2(certBytes, pwd);
            handler.ClientCertificates.Add(cert);
            using (var client = new HttpClient(handler))
            {
                var content = new StringContent(contentStr, Encoding.UTF8, dataType);
                var resposne = await client.PostAsync(url, content);
                return await resposne.Content.ReadAsStringAsync();
            }
        }

        /// <summary>
        /// 证书请求支持tls1.2
        /// </summary>
        /// <param name="contentStr"></param>
        /// <param name="url"></param>
        /// <param name="certBytes"></param>
        /// <param name="pwd"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public static async Task<string> CertPostAsyncTLS12(string contentStr, string url, byte[] certBytes, string pwd, string dataType = "text/xml")
        {
            var handler = new HttpClientHandler();
            X509Certificate2 cert = X509Certificate2Store.GetX509Certificate2(certBytes, pwd);
            handler.ClientCertificates.Add(cert);
            using (var client = new HttpClient(handler))
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(checkValidateResult);
                var content = new StringContent(contentStr, Encoding.UTF8, dataType);
                var resposne = await client.PostAsync(url, content);
                return await resposne.Content.ReadAsStringAsync();
            }
        }

        public static async Task<String> CertPostAsyncSSL(string contentStr, string mchID, string url, byte[] certBytes, string pwd, string dataType = "text/xml")
        {
            System.GC.Collect();//垃圾回收，回收没有正常关闭的http连接
            string result = "";//返回结果

            HttpWebRequest request = null;
            HttpWebResponse response = null;
            Stream reqStream = null;

            try
            {
                //设置最大连接数
                ServicePointManager.DefaultConnectionLimit = 200;
                //设置https验证方式
                if (url.StartsWith("https", StringComparison.OrdinalIgnoreCase))
                {
                    ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(checkValidateResult);
                }
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                /***************************************************************
                * 下面设置HttpWebRequest的相关属性
                * ************************************************************/
                request = (HttpWebRequest)WebRequest.Create(url);
                string USER_AGENT = string.Format("WXPaySDK/{3} ({0}) .net/{1} {2}", Environment.OSVersion, Environment.Version, mchID, typeof(HttpUtil).Assembly.GetName().Version);
                request.UserAgent = USER_AGENT;
                request.Method = "POST";
                request.Timeout = 10 * 1000;

                //设置代理服务器
                //WebProxy proxy = new WebProxy();                          //定义一个网关对象
                //proxy.Address = new Uri(WxPayConfig.PROXY_URL);              //网关服务器端口:端口
                //request.Proxy = proxy;

                //设置POST的数据类型和长度
                request.ContentType = "text/xml";
                byte[] data = System.Text.Encoding.UTF8.GetBytes(contentStr);
                request.ContentLength = data.Length;

                //使用证书
                X509Certificate2 cert = X509Certificate2Store.GetX509Certificate2(certBytes, pwd);
                request.ClientCertificates.Add(cert);


                //往服务器写入数据
                reqStream = request.GetRequestStream();
                reqStream.Write(data, 0, data.Length);
                reqStream.Close();

                //获取服务端返回
                response = (HttpWebResponse)request.GetResponse();

                //获取服务端返回数据
                StreamReader sr = new StreamReader(response.GetResponseStream(), Encoding.UTF8);
                result = sr.ReadToEnd().Trim();
                sr.Close();
            }
            catch (System.Threading.ThreadAbortException e)
            {
                System.Threading.Thread.ResetAbort();
            }
            catch (WebException e)
            {
                //Log.Error("HttpService", e.ToString());
                //if (e.Status == WebExceptionStatus.ProtocolError)
                //{
                //    Log.Error("HttpService", "StatusCode : " + ((HttpWebResponse)e.Response).StatusCode);
                //    Log.Error("HttpService", "StatusDescription : " + ((HttpWebResponse)e.Response).StatusDescription);
                //}
                throw new Exception(e.Message.ToString());
            }
            catch (Exception e)
            {
                //Log.Error("HttpService", e.ToString());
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

        //Implement the ICertificatePolicy interface.
        //public class CertPolicy : ICertificatePolicy
        //{
        //    public bool CheckValidationResult(ServicePoint srvPoint,
        //    X509Certificate certificate, WebRequest request, int certificateProblem)
        //    {
        //        return true;
        //    }
        //}

        //总是返回true
        private static bool checkValidateResult(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }


        /// <summary>
        /// Post请求（编码特殊处理，解决中文乱码）
        /// </summary>
        /// <param name="contentStr"></param>
        /// <param name="url"></param>
        /// <param name="encoding"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public static async Task<String> PostAsyncWithEncode(string contentStr, string url, Encoding encoding, string dataType = "text/xml")
        {
            System.GC.Collect();//垃圾回收，回收没有正常关闭的http连接
            string result = "";//返回结果

            HttpWebRequest request = null;
            HttpWebResponse response = null;
            Stream reqStream = null;

            try
            {
                request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.Timeout = 10 * 1000;

                //设置POST的数据类型和长度
                request.ContentType = dataType;

                //Encoding gb18030 = Encoding.GetEncoding("GB18030");
                //byte[] data = gb18030.GetBytes(contentStr);
                byte[] data = System.Text.Encoding.UTF8.GetBytes(contentStr);
                request.ContentLength = data.Length;


                //往服务器写入数据
                reqStream = request.GetRequestStream();
                reqStream.Write(data, 0, data.Length);
                reqStream.Close();

                //获取服务端返回
                response = (HttpWebResponse)request.GetResponse();

                //获取服务端返回数据，
                StreamReader sr = new StreamReader(response.GetResponseStream(), encoding);
                result = sr.ReadToEnd().Trim();
                sr.Close();
            }
            catch (System.Threading.ThreadAbortException e)
            {
                System.Threading.Thread.ResetAbort();
            }
            catch (WebException e)
            {
                throw new Exception(e.Message.ToString());
            }
            catch (Exception e)
            {
                //Log.Error("HttpService", e.ToString());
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
    }
}