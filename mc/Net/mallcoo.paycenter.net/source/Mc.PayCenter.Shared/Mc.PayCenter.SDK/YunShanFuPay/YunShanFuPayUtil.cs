using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.PayUtil;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;

namespace Mc.PayCenter.SDK.YunShanFuPay
{
    /// <summary>
    /// 云闪付支付工具类
    /// </summary>
    public class YunShanFuPayUtil
    {
        //云闪付支付站点地址
        static readonly string YunShanFuPayDomainUrl = Util.GlobalConfigContainerUtil.Instance().YunShanFuDomainUrl;
        static Log _log = new Log(nameof(YunShanFuPayUtil));
        /// <summary>
        /// 统一下单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="openid"></param>
        /// <returns></returns>
        public static async Task<Tuple<string,string>> UnifiedOrder(PaymentOrder order, YunShanFuPayAccount account, string openid)
        {
            string methodPoth = "gateway/api/appTransReq.do";
            order.PayAccountVersion = account.Version;
            var request = new YunShanFuMinUnifiedData(order, account);


            //request.signature = MakeSign(request, account.PayKey);

            //request.signature = Sha256WithRSASign(request);

            var signString = GetSignStr(request);

            request.signature = YunShanFuSecurity.MakeSign(signString, request.Cert.PrivateKey);
            var content = YunShanFuDataBuilder.ToUrlData(request);
            return new Tuple<string, string>(content, await PostAsync(content, methodPoth));
        }


        public static string GetSignStr(object t)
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
            //待验签字符串
            string strBeforSign = sb.ToString().TrimEnd('&');
            return strBeforSign;
        }

        /// <summary>
        /// 订单查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<string> OrderQuery(PaymentOrder order, YunShanFuPayAccount account)
        {
            string methodPoth = "gateway/api/queryTrans.do";
            var request = new YunShanFuMinQueryData(order, account);
            var signString = GetSignStr(request);
            request.signature = YunShanFuSecurity.MakeSign(signString, request.Cert.PrivateKey);
            var content = YunShanFuDataBuilder.ToUrlData(request);
            var result = await PostAsync(content, methodPoth);
            return result;
        }


        /// <summary>
        /// 退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<string> DoRefund(RefundOrder order, PaymentOrder paymentOrder, YunShanFuPayAccount account)
        {
            string methodPoth = "gateway/api/backTransReq.do";
            var logSb = new StringBuilder();
            logSb.AppendLine($"云闪付退款单号：{order.Id},支付单号：{order.PayOrderId}");
            var request = new YunShanFuMinRefundData(order, paymentOrder, account);
            var signString = GetSignStr(request);
            request.signature = YunShanFuSecurity.MakeSign(signString, request.Cert.PrivateKey);
            var content = YunShanFuDataBuilder.ToUrlData(request);
            return await PostAsync(content, methodPoth);
        }

        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<string> RefundQuery(RefundOrder order, YunShanFuPayAccount account)
        {
            string methodPoth = "gateway/api/queryTrans.do";
            var request = new YunShanFuMinRefundQueryData(order, account);
            var signString = GetSignStr(request);
            request.signature = YunShanFuSecurity.MakeSign(signString, request.Cert.PrivateKey);
            var content = YunShanFuDataBuilder.ToUrlData(request);
            return await PostAsync(content, methodPoth);
        }

        /// <summary>
        /// 接口请求
        /// </summary>
        /// <param name="content"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        static async Task<string> PostAsync(string content, string url)
        {
            string requestUrl = YunShanFuPayDomainUrl + url;
            _log.Info($"云闪付支付请求参数：{content},云闪付请求地址，{requestUrl}");
            var response = await HttpUtil.PostAsync(content, requestUrl, "application/x-www-form-urlencoded");
            _log.Info("云闪付支付请求结果" + response);
            return response;
        }

        static async Task<TResponse> PostAsync<TResponse>(string content, string url) where TResponse : YunShanFuBaseResult
        {
            string requestUrl = YunShanFuPayDomainUrl + url;
            _log.Info($"云闪付支付请求参数：{content},云闪付请求地址，{requestUrl}");
            var response = await HttpUtil.PostAsync(content, requestUrl, "application/x-www-form-urlencoded");
            _log.Info("云闪付支付请求结果" + response);
            var result = JsonConvert.DeserializeObject<TResponse>(response);
            return result;
        }


        /// <summary>
        /// 验签
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="publicKey"></param>
        /// <returns></returns>
        public static  bool ValidateSign(string notify, string publicKey)
        {
            return YunShanFuDataBuilder.ValidateSign(notify, publicKey);
        }


        #region    签名相关

        #region sha256加签
        /// <summary>
        /// 生成签名
        /// </summary>
        /// <param name="t"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string MakeSign(object t, string key)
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
            //待验签字符串
            string strBeforSign = sb.ToString().TrimEnd('&') + "&" + SignWithSHA256(key, System.Text.Encoding.UTF8);
            return SignWithSHA256(strBeforSign, System.Text.Encoding.UTF8);
        }
      
        #endregion

        protected static string Sha256WithRSASign<TRequest>(TRequest request) where TRequest : YunShanFuBaseData
        {

            var dic = TypeInfoUtil.GetSignDictionary(request);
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


            string strBeforSign = SignWithSHA256(sb.ToString().TrimEnd('&'), System.Text.Encoding.UTF8);


            return "";
            ////签名字符串私钥加密
            //string signature = Convert.ToBase64String(request.Cert.GetRSAPrivateKey().SignData(Encoding.UTF8.GetBytes(strBeforSign), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
            //return signature;
        }



        /// <summary>
        /// SHA256签名
        /// </summary>
        /// <param name="dataStr"></param>
        /// <param name="encoding"></param>
        /// <returns></returns>
        public static String SignWithSHA256(string dataStr, Encoding encoding)
        {
            byte[] sourceByte = encoding.GetBytes(dataStr);
            SHA256 sha256 = new SHA256CryptoServiceProvider();
            byte[] cryByte = sha256.ComputeHash(sourceByte);
            return byteToHexStr(cryByte);
        }

        //将数组转换成16进制字符串
        private static string byteToHexStr(byte[] bytes)
        {
            string returnStr = "";
            if (bytes != null)
            {
                for (int i = 0; i < bytes.Length; i++)
                {
                    returnStr += bytes[i].ToString("X2");
                }
            }
            return returnStr.ToLower();
        }
        #endregion
    }
}
