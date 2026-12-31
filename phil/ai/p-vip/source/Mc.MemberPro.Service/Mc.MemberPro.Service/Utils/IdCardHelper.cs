using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ApiStore.Api
{
    /// <summary>
    /// 实名认证API
    /// https://market.aliyun.com/products/56928004/cmapi016424.html?spm=5176.11065268.1996646101.searchclickresult.38c58cf44cxHQm#sku=yuncode10424000010
    /// </summary>
    public class IdCardHelper
    {
        private const string host = "https://1.api.apistore.cn";
        private const string path = "/idcard3";
        private const string method = "POST";

        public static IdCardJsonResult CheckIdCardAuthentication(string appCode, string IDNumber, string realName)
        {
            var returnText = Post(appCode, IDNumber, realName);
            return GetResult<IdCardJsonResult>(returnText);
        }
        private static string Post(string appCode, string IDNumber, string realName)
        {
            string querys = "";
            string bodys = string.Format("cardNo={0}&realName={1}", IDNumber, realName);
            string url = host + path;
            HttpWebRequest httpRequest = null;
            HttpWebResponse httpResponse = null;

            if (0 < querys.Length)
            {
                url = url + "?" + querys;
            }

            if (host.Contains("https://"))
            {
                ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(CheckValidationResult);
                httpRequest = (HttpWebRequest)WebRequest.CreateDefault(new Uri(url));
            }
            else
            {
                httpRequest = (HttpWebRequest)WebRequest.Create(url);
            }
            httpRequest.Method = method;
            httpRequest.Headers.Add("Authorization", "APPCODE " + appCode);
            //根据API的要求，定义相对应的Content-Type
            httpRequest.ContentType = "application/x-www-form-urlencoded; charset=UTF-8";
            if (0 < bodys.Length)
            {
                byte[] data = Encoding.UTF8.GetBytes(bodys);
                using (Stream stream = httpRequest.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }
            }
            try
            {
                httpResponse = (HttpWebResponse)httpRequest.GetResponse();
            }
            catch (WebException ex)
            {
                httpResponse = (HttpWebResponse)ex.Response;
            }

            Stream st = httpResponse.GetResponseStream();
            StreamReader reader = new StreamReader(st, Encoding.GetEncoding("utf-8"));

            var result = reader.ReadToEnd();
            return result;
        }

        public static bool CheckValidationResult(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors errors)
        {
            return true;
        }


        private static T GetResult<T>(string returnText)
        {
            if (returnText.Contains("error_code"))
            {
                //可能发生错误
                var errorResult = Newtonsoft.Json.JsonConvert.DeserializeObject<BaseJsonResult>(returnText);
                if (errorResult.error_code != Errorcode.认证通过)
                {
                    //发生错误
                    throw new IdCardException((int)errorResult.error_code,
                        string.Format("错误代码：{0}，说明：{1}",
                                      (int)errorResult.error_code,
                                      errorResult.reason));
                }
            }
            var result = Newtonsoft.Json.JsonConvert.DeserializeObject<T>(returnText);

            return result;
        }
    }

    public class BaseJsonResult
    {
        /// <summary>
        /// 状态码
        /// </summary>
        public Errorcode error_code { get; set; }
        /// <summary>
        /// 状态描述
        /// </summary>
        public string reason { get; set; }
        /// <summary>
        /// 唯一订单号
        /// </summary>
        public string ordersign { get; set; }
    }

    public class IdCardJsonResult: BaseJsonResult
    {

    }


    public enum Errorcode
    {
        认证通过 = 0,
        参数不完整 = 80001,
        姓名格式不正确 = 80003,
        身份证号码格式不正确 = 80004,
        身份证中心维护_请稍后重试 = 80008,
        无此身份证号码 = 90033,
        认证不通过 = 90099,
    }

    public class IdCardException : Exception
    {
        public int Code { get; set; }
        public IdCardException(int code, string message): base(message)
        {
            Code = code;
        }
    }

    /// <summary>
    /// 验证次数过多
    /// </summary>
    public class IdCardAuthenTimesException : Exception
    {
        public int Code { get; set; }
        public IdCardAuthenTimesException(int code,string message= "认证失败，认证次数过多！") : base(message)
        {
            Code = code;
        }
    }
}
