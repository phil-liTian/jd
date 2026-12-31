using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Mc.PayCenter.SDK.WxBusinessPay
{
    public class WxBusinessHttpHandler: HttpClientHandler
    {
        /// <summary>
        /// 商户号
        /// </summary>
        private readonly string merchantId;
        /// <summary>
        /// 证书序列号
        /// </summary>
        private readonly string serialNo;
        /// <summary>
        /// 加密文件
        /// </summary>
        private readonly RSA rsa;
        /// <summary>
        /// 加签数据
        /// </summary>
        private readonly string json;
        /// <summary>
        /// 是否需要加密敏感数据
        /// </summary>
        private readonly bool isNeedEncrypt;
        /// <summary>
        /// 是否支付公钥
        /// </summary>
        private readonly bool isUsePayPub;
        /// <summary>
        /// 支付平台证书序列号
        /// </summary>
        private readonly string payPlatformSerialNo;


        public WxBusinessHttpHandler(X509Certificate2 x509, string json = "", bool isNeedEncrypt = false, bool isUsePayPub = false, string platformSeriaNo = "")
        {
            this.rsa = x509.GetRSAPrivateKey();
            this.serialNo = x509.SerialNumber;
            this.merchantId = x509.SubjectName.Name.Substring(x509.SubjectName.Name.IndexOf("CN=") + 3);
            this.json = json;
            this.payPlatformSerialNo = platformSeriaNo;
            this.isUsePayPub = isUsePayPub;
            this.isNeedEncrypt = isNeedEncrypt;
        }

        /// <summary>
        /// 提交
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        protected async override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken cancellationToken)
        {
            var auth = await BuildAuthAsync(request);
            string value = $"WECHATPAY2-SHA256-RSA2048 {auth}";
            request.Headers.Add("Authorization", value);
            request.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 6.1; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/36.0.1985.143 Safari/537.36");
            MediaTypeWithQualityHeaderValue mediaTypeWithQualityHeader = new MediaTypeWithQualityHeaderValue("application/json");
            request.Headers.Accept.Add(mediaTypeWithQualityHeader);
            request.Headers.AcceptCharset.Add(new StringWithQualityHeaderValue("utf-8"));
            //含有敏感数据，需要添加支付平台证书序列号
            if (isNeedEncrypt)
            {
                request.Headers.Add("Wechatpay-Serial", payPlatformSerialNo);
            }
            else 
            {
                //切换支付公钥模式，需要添加平台支付公钥ID
                if (isUsePayPub && !string.IsNullOrEmpty(payPlatformSerialNo))
                {
                    request.Headers.Add("Wechatpay-Serial", payPlatformSerialNo);
                }
            }
            return await base.SendAsync(request, cancellationToken);
        }
        /// <summary>
        /// 创建接口认证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        protected async Task<string> BuildAuthAsync(HttpRequestMessage request)
        {
            string method = request.Method.ToString();
            string body = "";
            if (method == "POST" || method == "PUT" || method == "PATCH")
            {
                if (!string.IsNullOrEmpty(json))
                    body = json;
                else
                {
                    var content = request.Content;
                    body = await content.ReadAsStringAsync();
                }
            }
            string uri = request.RequestUri.PathAndQuery;
            var timestamp = DateTimeOffset.Now.ToUnixTimeSeconds();
            string nonce = Guid.NewGuid().ToString("n");
            string message = $"{method}\n{uri}\n{timestamp}\n{nonce}\n{body}\n";
            string signature = Sign(message);
            return $"mchid=\"{merchantId}\",nonce_str=\"{nonce}\",timestamp=\"{timestamp}\",serial_no=\"{serialNo}\",signature=\"{signature}\"";
        }
        /// <summary>
        /// 加密
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        protected string Sign(string message)
        {
            //签名字符串私钥加密
            string signature = Convert.ToBase64String(rsa.SignData(Encoding.UTF8.GetBytes(message), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
            return signature;
        }
    }
}
