using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 全民付微信公众号支付请求Client
    /// </summary>
    public class QmfWxPayClient
    {
        protected static Log _log = new Log("QmfWxClient");

        /// <summary>
        /// 带有请求头的Post请求
        /// </summary>
        /// <param name="authorization"></param>
        /// <param name="url"></param>
        /// <param name="contentStr"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public static async Task<String> PostAsyncWithHeader(string authorization, string url, string contentStr = "", string dataType = "application/json")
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
                request.Timeout = 10 * 1000;

                if (url.StartsWith("https", StringComparison.OrdinalIgnoreCase))
                {
                    ServicePointManager.ServerCertificateValidationCallback = RemoteCertificateValidationCallback;
                }
                //header公钥
                request.Headers.Add("Authorization", authorization);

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
            catch (Exception e)
            {
                _log.Info("全民付微信公众号支付Post异常:{0}", e);
                throw new McPayException(ResponseCode.ChannelServiceError);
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
