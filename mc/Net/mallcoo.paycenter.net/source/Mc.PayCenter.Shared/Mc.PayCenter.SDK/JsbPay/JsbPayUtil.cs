using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Encrypt;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 江苏银行一码付
    /// </summary>
    public class JsbPayUtil
    {
        /// <summary>
        /// 江苏银行接口网关地址，所有接口都是同一个地址，不同接口传不同的"service"参数
        /// </summary>
        const string JsbPayUrl = "https://epaytest.jsbchina.cn:9999/eis/merchant/merchantServices.htm";

        //江苏银行一码付站点地址
        static readonly string JsbDomainUrl = GlobalConfigContainerUtil.Instance().JsbDomainUrl;


        protected static Log _log = new Log("JsbPayUtil");


        /// <summary>
        /// 统一下单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<JsbPayExcuteResult> UnifiedOrder(PaymentOrder order, JsbPayAccount account)
        {
            //创建请求参数实体
            var request = new JsbPayRequest(order, account);
            var response = await ExcuteAsync<JsbPayRequest>(request, account);
            return response;
        }
        /// <summary>
        /// 退款处理
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="paymentOrder"></param>
        /// <returns></returns>
        public static async Task<JsbPayExcuteResult> DoRefund(RefundOrder order, JsbPayAccount account, PaymentOrder paymentOrder)
        {
            //创建请求参数实体
            var request = new JsbRefundRequest(order, account, paymentOrder);
            var response = await ExcuteAsync<JsbRefundRequest>(request, account);
            return response;
        }
        /// <summary>
        /// 订单查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<JsbPayExcuteResult> OrderQuery(PaymentOrder order, JsbPayAccount account)
        {
            //创建请求参数实体
            var request = new JsbPayQueryRequest(order, account);
            var response = await ExcuteAsync<JsbPayQueryRequest>(request, account);
            return response;
        }

        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<JsbPayExcuteResult> RefundQuery(RefundOrder order, JsbPayAccount account)
        {
            //创建请求参数实体
            var request = new JsbRefundQueryRequest(order, account);
            //执行
            var response = await ExcuteAsync<JsbRefundQueryRequest>(request, account);
            return response;
        }

        /// <summary>
        /// 执行
        /// </summary>
        /// <typeparam name="TRequest"></typeparam>
        /// <param name="request"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        static async Task<JsbPayExcuteResult> ExcuteAsync<TRequest>(TRequest request, JsbPayAccount account) where TRequest : JsbPayRequestBase
        {
            JsbPayExcuteResult result = new JsbPayExcuteResult();
            var signDic = PayUtil.TypeInfoUtil.GetSignDictionary(request);
            //生成签名
            var signContent = MakeSign(signDic, account.Certificate, account.CertPassword);
            request.sign = signContent;
            var requestDic = PayUtil.TypeInfoUtil.GetRequestDictionary(request);
            var requestContent = BuilderRequestString(requestDic);
            _log.Info("JsbPayUrl-Request:{0}", requestContent);
            var response = await HttpUtil.PostAsync(requestContent, JsbDomainUrl);
            _log.Info("JsbPayUrl-Result:{0}", response);

            if (!response.Contains("&"))
            {
                throw new Entity.Exceptions.McPayException(ResponseCode.UnifiedOrderFaild, response);
            }
            if (ValidateSign(response, account))
            {
                result.RequestInfo = requestContent;
                result.ResponseInfo = response;
                return result;
            }
            throw new Entity.Exceptions.McPayException(ResponseCode.VerifySignFaild);
        }

        /// <summary>
        /// 验签
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static bool ValidateSign(string notify, JsbPayAccount account)
        {
            string sign = "";
            var ary = notify.Split('&');
            if (ary.Length > 1)
            {
                var dic = new SortedDictionary<string, string>();
                foreach (var str in ary)
                {
                    var index = str.IndexOf('=');
                    if (index < 0)
                        continue;
                    var key = str.Substring(0, index);
                    var value = str.Substring(index + 1, str.Length - index - 1);
                    //sign需要URL解码后用于后续验证
                    if (key == "sign")
                    {
                        sign = value;
                        continue;
                    }
                    else if (key == "signType")
                    {
                        continue;
                    }
                    dic.Add(key, System.Web.HttpUtility.UrlDecode(value));
                }
                var keys = dic.Keys.ToArray();
                Array.Sort(keys, string.CompareOrdinal);
                StringBuilder sb = new StringBuilder();
                foreach (string key in keys)
                {
                    string pkey = key;
                    string pvalue = dic[key];
                    sb.Append(pkey + "=" + pvalue + "&");
                }
                var signStr = sb.ToString().TrimEnd('&');

                if (!string.IsNullOrEmpty(sign))
                {
                    return RSAVerifySign(signStr, account.BankPubCert, account.CertPassword, sign);
                }
            }
            return true;
        }


        /// <summary>
        /// 创建签名
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <param name="signType"></param>
        /// <returns></returns>
        public static string MakeSign(SortedDictionary<string, object> dataDic, byte[] privateKey, string certPwd)
        {
            var unSignContent = BuilderRequestString(dataDic);
            return SHA1WithRSASign(unSignContent, privateKey, certPwd);

        }

        /// <summary>
        /// 验签
        /// </summary>
        /// <param name="unSignContent"></param>
        /// <param name="privateKey"></param>
        /// <param name="certPwd"></param>
        /// <param name="signContent"></param>
        /// <returns></returns>
        private static bool RSAVerifySign(string unSignContent, byte[] privateKey, string certPwd, string signContent)
        {
            try
            {
                var x509 = X509Certificate2Store.GetX509Certificate2(privateKey, certPwd);
                var rsa = x509.GetRSAPublicKey();
                {
                    byte[] inputBytes = Encoding.UTF8.GetBytes(unSignContent);
                    byte[] rgbSignature = Convert.FromBase64String(signContent);
                    var result = rsa.VerifyData(inputBytes, rgbSignature, HashAlgorithmName.SHA1, RSASignaturePadding.Pkcs1);
                    return result;
                }
            }
            catch
            {
                return false;
            }

        }

        /// <summary>
        /// SHA1WithRSA加签
        /// </summary>
        /// <param name="content"></param>
        /// <param name="publicKey"></param>
        /// <returns></returns>
        private static string SHA1WithRSASign(string unSignContent, byte[] privateKey, string certPwd)
        {

            try
            {
                var x509 = X509Certificate2Store.GetX509Certificate2(privateKey, certPwd);
                var rsa = x509.GetRSAPrivateKey();
                {

                    byte[] inputBytes = Encoding.UTF8.GetBytes(unSignContent);
                    byte[] signData = rsa.SignData(inputBytes, HashAlgorithmName.SHA1, RSASignaturePadding.Pkcs1);
                    var result = Convert.ToBase64String(signData);

                    return result;
                }
            }
            catch (Exception ex)
            {
                return "";
            }
        }




        /// <summary>
        /// 创建请求参数
        /// </summary>
        /// <param name="dataDic"></param>
        /// <returns></returns>
        private static string BuilderRequestString(SortedDictionary<string, object> dataDic)
        {
            StringBuilder signSb = new StringBuilder();
            foreach (var keyValuePair in dataDic)
            {

                if (keyValuePair.Value is ValueType || keyValuePair.Value is string)
                    signSb.Append($"{keyValuePair.Key}={keyValuePair.Value}&");
                else
                    signSb.Append($"{keyValuePair.Key}={JsonConvert.SerializeObject(keyValuePair.Value)}&");
            }
            //转url格式
            var signString = signSb.ToString().TrimEnd('&');
            return signString;

        }
    }
}
