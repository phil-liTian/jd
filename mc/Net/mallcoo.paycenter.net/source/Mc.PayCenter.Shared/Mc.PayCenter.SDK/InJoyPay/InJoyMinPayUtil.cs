using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.InJoyPay;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 卓悦汇
    /// </summary>
    public class InJoyMinPayUtil
    {
        //卓悦付站点地址
        static readonly string InJoyPayDomainUrl = Util.GlobalConfigContainerUtil.Instance().InJoyPayDomainUrl;

        static Log _log = new Log(nameof(InJoyMinPayUtil));

        /// <summary>
        /// 小程序统一下单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="openid"></param>
        /// <returns></returns>
        public static async Task<Tuple<InJoyMinPayUnifiedResponse, string>> WxMinUnifiedOrder(PaymentOrder order, InJoyPayAccount account, string openid)
        {
            order.PayAccountVersion = account.Version;
            var request = new InJoyPayUnifiedRequest(order, account, openid);
            request.sign = MakeSign(request,account.PrivateCert);

            var content =ToUrlData(request);

            var result = await PostAsync<InJoyMinPayUnifiedResponse>(content);
            return new Tuple<InJoyMinPayUnifiedResponse, string>(result, content);
        }

        /// <summary>
        /// 订单查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<InJoyMinPayTradeQueryResponse> OrderQuery(PaymentOrder order, InJoyPayAccount account)
        {
            var request = new InJoyMinPayOrderQueryRequest(order, account);
            request.sign = MakeSign(request, account.PrivateCert);
            var content = ToUrlData(request);
            return await PostAsync<InJoyMinPayTradeQueryResponse>(content);
        }

        /// <summary>
        /// 退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<InJoyMinPayRefundResponse> DoRefund(RefundOrder order, InJoyPayAccount account)
        {
            var request = new InJoyMinPayRefundRequest(order, account);
            request.sign = MakeSign(request, account.PrivateCert);
            var content = ToUrlData(request);
            return await PostAsync<InJoyMinPayRefundResponse>(content);
        }

        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<InJoyMinPayTradeQueryResponse> RefundQuery(RefundOrder order, InJoyPayAccount account)
        {
            var request = new InJoyMinPayRefundQueryRequest(order, account);
            request.sign = MakeSign(request, account.PrivateCert);
            var content = ToUrlData(request);
            return await PostAsync<InJoyMinPayTradeQueryResponse>(content);
        }

        #region 私用方法
        /// <summary>
        /// 将请求实体改为form表单格式字符串
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <returns></returns>
        public static string ToUrlData<T>(T t) where T : InJoyPayBaseRequest
        {
            var dic = GetParamDic(t);
            var sb = new StringBuilder();
            foreach (KeyValuePair<string, string> pair in dic)
            {
                sb.Append($"{pair.Key}={HttpUtility.UrlEncode(pair.Value)}&");
            }
            return sb.ToString().TrimEnd('&');
        }
        /// <summary>
        /// 获取参数字典
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <returns></returns>
        public static IDictionary<string, string> GetParamDic<T>(T t) where T : InJoyPayBaseRequest
        {
            //取请求参数类型所有需要用于请求的参数信息（无论是否需要用于签名）
            var dic = t.GetRequestDictionary();
            var result = new Dictionary<string, string>();
            foreach (KeyValuePair<string, object> pair in dic)
            {
                //字段值不能为null，会影响后续流程
                if (pair.Value == null)
                {
                    continue;
                }
                //类型为decimal且值为0时不加入
                if (pair.Value is decimal && (decimal)pair.Value == 0)
                {
                    continue;
                }
                //为时间格式且为空值时不加入
                if (pair.Value is DateTime && (DateTime)pair.Value == DateTime.MinValue)
                    continue;
                //如果是值类型或String类型，直接转为字符串后添加，否则直接用json.net序列化
                if (pair.Value is ValueType || pair.Value is string)
                    result.Add(pair.Key, pair.Value.ToString());
                else
                {
                    var jSetting = new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore };
                    result.Add(pair.Key, JsonConvert.SerializeObject(pair.Value, Formatting.Indented, jSetting));
                }
            }
            return result;
        }
        #endregion


        #region    签名相关
        /// <summary>
        /// 生成签名
        /// </summary>
        /// <param name="t"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string MakeSign(object t, byte[] privateKey)
        {
            var dic = t.GetSignDictionary();
            StringBuilder sb = new StringBuilder();
            foreach (var keyValuePair in dic)
            {
                if (keyValuePair.Value is int && ((int)keyValuePair.Value == 0 && keyValuePair.Key != "attach"))
                    continue;
                if (keyValuePair.Value is DateTime)
                    sb.Append(keyValuePair.Key + "=" + ((DateTime)keyValuePair.Value).ToString("yyyyMMddHHmmss") + "&");
                else
                    sb.Append(keyValuePair.Key + "=" + keyValuePair.Value + "&");
            }
            string unSignContent = sb.ToString().TrimEnd('&');
            var key = Convert.ToBase64String(privateKey);
            return signSha256WithRSAByPrivateKey(unSignContent,key);
        }
        /// <summary>
        /// sha256WithRSA加签
        /// </summary>
        /// <param name="data"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string signSha256WithRSAByPrivateKey(string data, string key)
        {
            String priKey = key.Trim();
            String xmlPrivateKey = RSAPrivateKeyJava2DotNet(priKey);
            ////加载私钥  
            //RSACryptoServiceProvider privateRsa = new RSACryptoServiceProvider();
            //privateRsa.FromXmlString(xmlPrivateKey);

            RSA rsaPri = RSA.Create();
            rsaPri.FromXmlString(xmlPrivateKey);
            byte[] signData = rsaPri.SignData(Encoding.UTF8.GetBytes(data), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            return Convert.ToBase64String(signData);
            ////签名返回
            //using (var sha256 = new SHA256CryptoServiceProvider())
            //{
            //    var signData = privateRsa.SignData(Encoding.UTF8.GetBytes(data), sha256);
            //    return Convert.ToBase64String(signData);
            //}
        }
        /// <summary>
        /// RSA私钥格式转换，java->.net
        /// </summary>
        /// <param name="privateKey">java生成的RSA私钥</param>
        /// <returns></returns>
        private static string RSAPrivateKeyJava2DotNet(string privateKey)
        {
            RsaPrivateCrtKeyParameters privateKeyParam = (RsaPrivateCrtKeyParameters)PrivateKeyFactory.CreateKey(Convert.FromBase64String(privateKey));

            return string.Format("<RSAKeyValue><Modulus>{0}</Modulus><Exponent>{1}</Exponent><P>{2}</P><Q>{3}</Q><DP>{4}</DP><DQ>{5}</DQ><InverseQ>{6}</InverseQ><D>{7}</D></RSAKeyValue>",
                Convert.ToBase64String(privateKeyParam.Modulus.ToByteArrayUnsigned()),
                Convert.ToBase64String(privateKeyParam.PublicExponent.ToByteArrayUnsigned()),
                Convert.ToBase64String(privateKeyParam.P.ToByteArrayUnsigned()),
                Convert.ToBase64String(privateKeyParam.Q.ToByteArrayUnsigned()),
                Convert.ToBase64String(privateKeyParam.DP.ToByteArrayUnsigned()),
                Convert.ToBase64String(privateKeyParam.DQ.ToByteArrayUnsigned()),
                Convert.ToBase64String(privateKeyParam.QInv.ToByteArrayUnsigned()),
                Convert.ToBase64String(privateKeyParam.Exponent.ToByteArrayUnsigned()));
        }
        /// <summary>
        /// 验签
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="payKey"></param>
        /// <returns></returns>
        public static bool ValidateSign(string notify, string publicKey)
        {
            string sign = "";
            var ary = notify.Split('&');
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
                dic.Add(key, HttpUtility.UrlDecode(value));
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
            //String result = sb.ToString().Substring(0, sb.ToString().Length - 1);
            var signStr = sb.ToString().TrimEnd('&');
            RSA rsaPub = RSA.Create();
            rsaPub.ImportSubjectPublicKeyInfo(Convert.FromBase64String(publicKey), out _);
            bool bVerifyResultOriginal = rsaPub.VerifyData(Encoding.UTF8.GetBytes(signStr), Convert.FromBase64String(sign), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            return bVerifyResultOriginal;
        }

        #endregion

        /// <summary>
        /// 提交请求
        /// </summary>
        /// <typeparam name="TResponse"></typeparam>
        /// <param name="content"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        static async Task<TResponse> PostAsync<TResponse>(string content) where TResponse:InJoyPayBaseResponse
        {
            _log.Info($"卓悦汇小程序支付请求参数：{content}");
            var response = await InJoyPayClient.PostAsyncWithHeader(InJoyPayDomainUrl, content);
            _log.Info("卓悦汇小程序支付请求结果" + response);
            var result = JsonConvert.DeserializeObject<TResponse>(response);
            return result;
        }
    }
}
