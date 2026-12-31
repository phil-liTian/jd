using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Util
{
    public class WeixinHttpHandler : HttpClientHandler
    {
        /// <summary>
        /// 商户号
        /// </summary>
        private readonly string mchid;
        /// <summary>
        /// 证书序列号
        /// </summary>
        private readonly string serialNo;
        /// <summary>
        /// 加密文件
        /// </summary>
        private readonly RSA rsa;
        /// <summary>
        /// 微信支付公钥ID
        /// </summary>
        private static readonly string wechatpaySerial = ConfigurationManager.AppSettings["WechatpaySerial"];
        public WeixinHttpHandler(X509Certificate2 x509,string mchid)
        {
            this.rsa = x509.GetRSAPrivateKey();
            this.serialNo = x509.SerialNumber;
            this.mchid = mchid;
        }
        protected async override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            //签名
            string method = request.Method.ToString();
            string body = "";
            if (method == "POST" || method == "PUT" || method == "PATCH")
            {
                var content = request.Content;
                body = await content.ReadAsStringAsync();
            }
            string uri = request.RequestUri.PathAndQuery;
            var timestamp = DateTimeOffset.Now.ToUnixTimeSeconds();
            string nonce = Path.GetRandomFileName();
            string message = $"{method}\n{uri}\n{timestamp}\n{nonce}\n{body}\n";
            //签名字符串私钥加密
            string signature = Convert.ToBase64String(rsa.SignData(Encoding.UTF8.GetBytes(message), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
            //接口认证
            var auth = $"mchid=\"{mchid}\",nonce_str=\"{nonce}\",timestamp=\"{timestamp}\",serial_no=\"{serialNo}\",signature=\"{signature}\"";
            string value = $"WECHATPAY2-SHA256-RSA2048 {auth}";
            request.Headers.Add("Authorization", value);
            request.Headers.Add("User-Agent", @"Mozilla/5.0 (compatible; Baiduspider/2.0; +http://www.baidu.com/search/spider.html)");
            request.Headers.Add("Accept", @"text/html,application/xhtml+xml,application/xml,application/json;q=0.9,image/webp,*/*;q=0.8");
            if (!string.IsNullOrEmpty(wechatpaySerial))
            {
                request.Headers.Add("Wechatpay-Serial", wechatpaySerial);
            }
            //接口访问
            return await base.SendAsync(request, cancellationToken);
        }
    }
}