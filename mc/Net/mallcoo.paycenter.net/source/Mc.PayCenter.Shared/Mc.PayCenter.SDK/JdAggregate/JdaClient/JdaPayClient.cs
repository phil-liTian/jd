using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.JdAggregate.JdaRequest;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Mc.PayCenter.SDK.JdAggregate.JdaClient
{
    /// <summary>
    /// 京东聚合支付请求Client
    /// </summary>
    public class JdaPayClient
    {
        //京东聚合支付站点路径
        static readonly string JdAggregateDomainUrl = GlobalConfigContainerUtil.Instance().JdAggregateDomainUrl;

        protected static Log _log = new Log("JdaPayClient");

        /// <summary>
        /// 签名
        /// </summary>
        /// <param name="content"></param>
        /// <param name="encode"></param>
        /// <param name=""></param>
        /// <returns></returns>
        public static string MakeSign(string content, Encoding encode)
        {
            try
            {
                SHA1 sha1 = new SHA1CryptoServiceProvider();//创建SHA1对象
                byte[] bytes_in = encode.GetBytes(content);//将待加密字符串转为byte类型
                byte[] bytes_out = sha1.ComputeHash(bytes_in);//Hash运算
                sha1.Dispose();//释放当前实例使用的所有资源
                string result = BitConverter.ToString(bytes_out);//将运算结果转为string类型
                result = result.Replace("-", "");
                return result.ToUpper();
            }
            catch (Exception ex)
            {
                throw new Exception("SHA1加密出错：" + ex.Message);
            }
        }

        /// <summary>
        /// 执行请求
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static async Task<TResponse> PostAsync<TRequest, TResponse>(TRequest request, JdaPayAccount account, string path) where TRequest : JdaBaseRequest
        {
            System.GC.Collect();//垃圾回收，回收没有正常关闭的http连接
            string result = "";//返回结果
            string content = JsonConvert.SerializeObject(request);
            string url = JdAggregateDomainUrl + path;

            //时间戳
            var timestamp = DateTimeOffset.Now.ToUnixTimeSeconds().ToString();
            //拼接待签名字符串
            var signDigest = $"secretKey={account.SecretKey}&timestamp={timestamp}&path={path}&body={content}";
            //获取签名   
            string signature = MakeSign(signDigest, Encoding.UTF8);
            //拼接请求地址
            string requestUrl = JdAggregateDomainUrl + path;
            string dataType = "application/json";

            HttpWebRequest webRequest = null;
            HttpWebResponse response = null;
            Stream reqStream = null;

            try
            {
                /***************************************************************
                * 下面设置HttpWebRequest的相关属性
                * ************************************************************/
                webRequest = (HttpWebRequest)WebRequest.Create(url);
                webRequest.Method = "POST";
                webRequest.Timeout = 10 * 1000;

                if (url.StartsWith("https", StringComparison.OrdinalIgnoreCase))
                {
                    ServicePointManager.ServerCertificateValidationCallback = RemoteCertificateValidationCallback;
                }

                //header公钥
                webRequest.Headers.Add("accesskey", account.Accesskey);
                //添加时间戳
                webRequest.Headers.Add("timestamp", timestamp);
                webRequest.Headers.Add("token", signature);

                //设置POST的数据类型和长度
                webRequest.ContentType = dataType;

                byte[] data = System.Text.Encoding.UTF8.GetBytes(content);
                _log.Info("京东聚合支付Post请求:{0}", content);
                _log.Info("京东聚合支付Post URL:{0}", url);
                webRequest.ContentLength = data.Length;

                //往服务器写入数据
                reqStream = webRequest.GetRequestStream();
                reqStream.Write(data, 0, data.Length);
                reqStream.Close();
                //获取服务端返回
                response = (HttpWebResponse)(await webRequest.GetResponseAsync());

                //获取服务端返回数据
                StreamReader sr = new StreamReader(response.GetResponseStream(), Encoding.UTF8);
                result = sr.ReadToEnd().Trim();
                _log.Info("京东聚合支付Post结果:{0}", result);

                sr.Close();
            }
            catch (Exception e)
            {
                _log.Info("京东聚合支付Post异常:{0}", e.Message);
                throw new McPayException(Enum.ResponseCode.ChannelNetWorkError, e.Message);
            }
            finally
            {
                //关闭连接和流
                if (response != null)
                {
                    response.Close();
                }
                if (webRequest != null)
                {
                    webRequest.Abort();
                }
            }
            return JsonConvert.DeserializeObject<TResponse>(result);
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

        /// <summary>
        /// 京东数科开放平台接口实现调用的机制
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static async Task<T1> PostOpenAsync<T, T1>(T request, string url)
        {
            using (var httpClient = new HttpClient())
            {
                httpClient.Timeout = new TimeSpan(0, 0, 3);
                string body = JsonConvert.SerializeObject(request);
                var content = new StringContent(body, Encoding.UTF8, "application/json");
                _log.Info("京东无pin试算Post:{0}", body);
                var response = await httpClient.PostAsync(url, content);
                var responseData = await response.Content.ReadAsStringAsync();
                _log.Info("京东无pin试算Post:{0}", responseData);
                return Newtonsoft.Json.JsonConvert.DeserializeObject<T1>(responseData);
            }
        }
    }
}
