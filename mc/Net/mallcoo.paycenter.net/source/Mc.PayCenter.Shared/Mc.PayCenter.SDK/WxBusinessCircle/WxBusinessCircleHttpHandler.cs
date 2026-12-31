using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCircle
{
    /// <summary>
    /// 微信商圈处理类
    /// </summary>
    public class WxBusinessCircleHttpHandler : HttpClientHandler
    {
        protected static Log _log = new Log("WxBusinessCircleHttpHandler");

        public static readonly HttpRequestOptionsKey<WxMallOfflinePayAccount> AccountOptionsKey = new HttpRequestOptionsKey<WxMallOfflinePayAccount>("WxMallOfflinePayAccount");

        public WxBusinessCircleHttpHandler()
        {
        }

        /// <summary>
        /// 提交
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        protected async override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (!request.Options.TryGetValue(AccountOptionsKey, out var account))
            {
                throw new InvalidOperationException("WxMallOfflinePayAccount must be provided in HttpRequestMessage.Options");
            }
            var auth = await BuildAuthAsync(request, account);
            string value = $"WECHATPAY2-SHA256-RSA2048 {auth}";
            request.Headers.Add("Authorization", value);
            request.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 6.1; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/36.0.1985.143 Safari/537.36");
            string requestId = Guid.NewGuid().ToString();
            request.Headers.Add("Request-ID", requestId);//加入request-id，便于和微信那边排查问题
            MediaTypeWithQualityHeaderValue mediaTypeWithQualityHeader = new MediaTypeWithQualityHeaderValue("application/json");
            request.Headers.Accept.Add(mediaTypeWithQualityHeader);
            request.Headers.AcceptCharset.Add(new StringWithQualityHeaderValue("utf-8"));
            _log.Info("Request-ID:" + requestId);
            //切换支付公钥模式，需要添加平台支付公钥ID
            if (account.IsUsePayPub && !string.IsNullOrEmpty(account.PlatformPayPubKeyId))
            {
                request.Headers.Add("Wechatpay-Serial", account.PlatformPayPubKeyId);
            }
            return await base.SendAsync(request, cancellationToken);
        }

        /// <summary>
        /// 创建接口认证
        /// </summary>
        /// <param name="request"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected async Task<string> BuildAuthAsync(HttpRequestMessage request, WxMallOfflinePayAccount account)
        {
            string method = request.Method.ToString();
            string body = "";
            if (method == "POST" || method == "PUT" || method == "PATCH")
            {
                var content = request.Content;
                if (content != null)
                {
                    body = await content.ReadAsStringAsync();
                }
            }
            string uri = request.RequestUri.PathAndQuery;
            var timestamp = DateTimeOffset.Now.ToUnixTimeSeconds();
            string nonce = Guid.NewGuid().ToString("n");
            string message = $"{method}\n{uri}\n{timestamp}\n{nonce}\n{body}\n";
            string signature = Sign(message, account);
            return $"mchid=\"{ account.Certificate.SubjectName.Name.Substring(account.Certificate.SubjectName.Name.IndexOf("CN=") + 3)}\",nonce_str=\"{nonce}\",timestamp=\"{timestamp}\",serial_no=\"{account.Certificate.SerialNumber}\",signature=\"{signature}\"";
        }

        /// <summary>
        /// 加密
        /// </summary>
        /// <param name="message"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected string Sign(string message, WxMallOfflinePayAccount account)
        {
            //签名字符串私钥加密
            string signature = Convert.ToBase64String(account.Certificate.GetRSAPrivateKey().SignData(Encoding.UTF8.GetBytes(message), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
            return signature;
        }
    }
}
