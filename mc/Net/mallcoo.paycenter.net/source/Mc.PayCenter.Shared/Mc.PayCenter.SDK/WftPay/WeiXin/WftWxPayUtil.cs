using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.WftPay.WeiXin.Request;
using Mc.PayCenter.SDK.WftPay.WeiXin.Response;
using Mc.PayCenter.SDK.WxPay;
using Mc.PayCenter.SDK.WxPay.WxClient;
using Mc.PayCenter.SDK.WxPay.WxRequest;
using Mc.PayCenter.SDK.WxPay.WxResult;
using Org.BouncyCastle.Asn1.Ocsp;

namespace Mc.PayCenter.SDK.WftPay.WeiXin
{
    public class WftWxPayUtil
    {
        const string WftWxPayUrl = "https://pay.swiftpass.cn/pay/gateway";
        /// <summary>
        /// 统一下单接口
        /// </summary>
        /// <param name="order">支付单</param>
        /// <param name="account">支付账户</param>
        /// <param name="openid">用户在公众号下的openid(如果支付方式为JSAPI则必传)</param>
        /// <returns></returns>
        public static async Task<UnifiedResponse> UnifiedOrder(PaymentOrder order, WftWxAccount account, string openid )
        {
            order.PayAccountVersion = account.Version;
            var request=new UnifiedRequest(order,account,openid);
            return await PostAsync<UnifiedResponse>(request);
        }
        /// <summary>
        /// 订单查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<QueryResponse> OrderQuery(PaymentOrder order, WftWxAccount account)
        {
            var request = new QueryRequest(order,account);
            return await PostAsync<QueryResponse>(request);
        }

        /// <summary>
        /// 退款请求
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<RefundResponse> Refund(RefundOrder order, WftWxAccount account)
        {
            var data = new RefundRequest(order,account);
            return await PostAsync<RefundResponse>(data);
        }
        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<RefundQueryResponse> RefundQuery(RefundOrder order, WftWxAccount account)
        {
            var data = new RefundQueryRequest(order,account);
            return await PostAsync<RefundQueryResponse>(data);
        }
        /// <summary>
        /// 验证通知签名
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="paykey"></param>
        /// <returns></returns>
        public static bool ValidateSign(string notify,string paykey)
        {
            //var result = XmlExtension.FromXml<WftWxNotify>(notify);
            //var sign1 = MakeSign(result, paykey);
            //return sign.Equals(result?.Sign);
            var xmlDoc = new XmlDocument();
            xmlDoc.XmlResolver = null;
            xmlDoc.LoadXml(notify);
            var root = xmlDoc.FirstChild;
            var nodes = root.ChildNodes;
            var elms = nodes.Cast<XmlElement>().ToList();
            var dic = new SortedDictionary<string, string>();
            var sign = "";
            var signType = "MD5";
            foreach (var elm in elms)
            {
                dic.Add(elm.Name, elm.InnerText);
            }

            if (dic.ContainsKey("sign"))
            {
                sign = dic["sign"];
                dic.Remove("sign");
            }

            if (dic.ContainsKey("sign_type"))
            {
                signType = dic["sign_type"];
            }
            var sb = new StringBuilder();
            foreach (var kv in dic)
            {
                if (!string.IsNullOrEmpty(kv.Value))
                    sb.Append(kv.Key + "=" + kv.Value + "&");
            }

            sb.Append("key=" + paykey);
            var signStr = sb.ToString();
            var newSign = "";
            switch (signType)
            {
                case "MD5":
                    //MD5加密
                    var md5 = MD5.Create();
                    var bs = md5.ComputeHash(Encoding.UTF8.GetBytes(signStr));
                    sb = new StringBuilder();
                    foreach (byte b in bs)
                    {
                        sb.Append(b.ToString("x2"));
                    }
                    //所有字符转为大写
                    newSign = sb.ToString().ToUpper();
                    break;
                //case "HMAC-SHA256":
                //    newSign = HmacSha256(signStr, paykey);
                //    break;
                default: throw new NotImplementedException("加密方式");
            }

            return newSign == sign;
        }

        public static bool ValidateSign(ResponseBase response, string key)
        {
            var sign = MakeSign(response, key);
            return sign.Equals(response?.Sign);
        }

        static async Task<TResponse> PostAsync<TResponse>(RequestBase request) where TResponse: ResponseBase 
        {
            request.Sign = MakeSign(request, request.PayKey);
            var content=request.ToXml();
            var response =await HttpUtil.PostAsync(content, WftWxPayUrl);
            var result= XmlExtension.FromXml<TResponse>(response);
            return result;
        }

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
            //转url格式
            string str = sb.ToString();//HttpUtility.UrlEncode(sb.ToString());
            //在string后加入API KEY
            str += "key=" + key;
            return Md5Sign(str);
        }

        static string Md5Sign(string content)
        {
            //MD5加密
            var md5 = MD5.Create();
            var bs = md5.ComputeHash(Encoding.UTF8.GetBytes(content));
            var sb = new StringBuilder();
            foreach (byte b in bs)
            {
                sb.Append(b.ToString("x2"));
            }
            //所有字符转为大写
            return sb.ToString().ToUpper();
        }
    }
}
