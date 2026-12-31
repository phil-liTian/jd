using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.UmsPay.Contract;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace Mc.PayCenter.SDK.UmsPay
{
    public class UmsPayUtil
    {
        static HttpClient _client = new HttpClient()
        {
            Timeout = TimeSpan.FromMilliseconds(3000)
        };
        static readonly string UmsPayUrl;
        static readonly string UmsQueryUrl;
        //static readonly UnionPayDataBuilder Builder = new UnionPayDataBuilder();
        static readonly string UmsRefundUrl;
        static readonly string UmsRefundQueryUrl;
        static readonly string UmsMinPayUrl;
        static UmsPayUtil()
        {
            UmsPayUrl = GlobalConfigContainerUtil.Instance().UmsPayUrl;
            UmsQueryUrl = GlobalConfigContainerUtil.Instance().UmsQueryUrl;
            UmsRefundUrl = GlobalConfigContainerUtil.Instance().UmsRefundUrl;
            UmsRefundQueryUrl = GlobalConfigContainerUtil.Instance().UmsRefundQueryUrl;
            UmsMinPayUrl = GlobalConfigContainerUtil.Instance().UmsMinPayUrl;
        }

        /// <summary>
        /// 统一下单接口
        /// </summary>
        /// <param name="order">支付单</param>
        /// <param name="account">支付账户</param>
        /// <param name="openid">用户在公众号下的openid(如果支付方式为JSAPI则必传)</param>
        /// <returns></returns>
        public static async Task<string> UnifiedOrder(PaymentOrder order, UmsWxPayAccount account, string openid)
        {
            order.PayAccountVersion = account.Version;
            var request = new UmsPayRequest(order, account);
            request.Sign = MakeSign(request, account.PayKey);
            return request.BuilderRequestString(UmsPayUrl);
        }
        /// <summary>
        /// 订单查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<UmsQueryResponse> OrderQuery(PaymentOrder order, UmsWxPayAccount account)
        {

            var request = new UmsQueryRequest(order, account);
            var result = await PostAsync<UmsQueryResponse>(request, UmsQueryUrl);
            return result;
        }

        /// <summary>
        /// 退款请求
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<UmsRefundResponse> Refund(RefundOrder order, UmsWxPayAccount account)
        {
            var data = new UmsRefundRequest(order, account);
            return await PostAsync<UmsRefundResponse>(data, UmsRefundUrl);
        }
        public static async Task<UmsRefundQueryResponse> RefundQuery(RefundOrder order, UmsWxPayAccount account)
        {
            var data = new UmsRefundQueryRequest(order, account);
            return await PostAsync<UmsRefundQueryResponse>(data, UmsRefundQueryUrl);
        }


        static async Task<TResponse> PostAsync<TResponse>(UmsRequestBase request, string url) where TResponse : UmsResponseBase
        {
            request.Sign = MakeSign(request, request.PayKey);
            var jSetting = new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore };
            var content = JsonConvert.SerializeObject(request, Formatting.Indented, jSetting);
            var response = await HttpUtil.PostAsync(content, url);
            var result = JsonConvert.DeserializeObject<TResponse>(response);
            return result;
        }
        ///// <summary>
        ///// 验证通知签名
        ///// </summary>
        ///// <param name="notify"></param>
        ///// <param name="key"></param>
        ///// <returns></returns>
        //public static bool ValidateSign(string notify, string key)
        //{
        //    var result = Builder.FromString<UmsPayNotify>(notify);
        //    var sign = MakeSign(notify, key);
        //    return sign.Equals(result?.Sign);
        //}

        public static bool ValidateSign(string notify, string payKey)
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
            var signStr = sb.ToString().TrimEnd('&') + payKey;
            var makeSign = Md5Sign(signStr);
            return makeSign.Equals(sign);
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
                    sb.Append(keyValuePair.Key + "=" + ((DateTime)keyValuePair.Value).ToString("yyyy-MM-dd HH:mm:ss") + "&");
                else if (keyValuePair.Value is string)
                    sb.Append(keyValuePair.Key + "=" + keyValuePair.Value + "&");
                else
                    sb.Append(keyValuePair.Key + "=" + JsonConvert.SerializeObject(keyValuePair.Value) + "&");
            }
            //转url格式
            string str = sb.ToString().TrimEnd('&');//HttpUtility.UrlEncode(sb.ToString());
            //在string后加入API KEY
            str += key;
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


        #region 银联商务小程序支付

        /// <summary>
        /// 银联商务小程序支付统一下单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="openid"></param>
        /// <returns></returns>
        public static async Task<Tuple<UmsMinPayReponse, string, string>> UmsMinUnifiedOrder(PaymentOrder order, UmsWxPayAccount account, string openId)
        {

            var requestInfo = "";
            order.PayAccountVersion = account.Version;
            //获取请求参数
            var request = new UmsMinPayRequest(order, account);
            Tuple<UmsMinPayReponse, string> result;

            openId = await HttpUtil.GetOpenId(openId, account.AppID, account.AppSecret);


            request.SubOpenId = openId;
            requestInfo = JsonConvert.SerializeObject(request);
            result = await ExcuteAsync(request, UmsMinPayUrl);
            return new Tuple<UmsMinPayReponse, string, string>(result.Item1, requestInfo, result.Item2);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public static async Task<Tuple<UmsMinPayReponse, string>> ExcuteAsync(UmsMinPayRequest request, string url)
        {
            request.Sign = MakeSign(request, request.PayKey);
            var jSetting = new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore };
            var content = JsonConvert.SerializeObject(request, Formatting.Indented, jSetting);
            var response = await HttpUtil.PostAsync(content, url);
            var result = JsonConvert.DeserializeObject<UmsMinPayReponse>(response);
            return new Tuple<UmsMinPayReponse, string>(result, response);
        }


        #endregion
    }
}
