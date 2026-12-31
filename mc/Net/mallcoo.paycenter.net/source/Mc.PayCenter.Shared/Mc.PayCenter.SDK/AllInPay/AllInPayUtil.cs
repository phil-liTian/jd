using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Entity.Subsidies;
using Mc.PayCenter.SDK.AllInPay.Request;
using Mc.PayCenter.SDK.AllInPay.Request.Subsidy;
using Mc.PayCenter.SDK.AllInPay.Response;
using Mc.PayCenter.SDK.AllInPay.Response.Subsidy;
using Mc.PayCenter.SDK.WxBusinessCirclePay;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using NPOI.POIFS.Crypt.Dsig;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace Mc.PayCenter.SDK.AllInPay
{
    public class AllInPayUtil
    {
        //通联支付站点地址
        static readonly string AllInPayDomainUrl = Util.GlobalConfigContainerUtil.Instance().AllInPayDomainUrl;

        static Log _log = new Log(nameof(AllInPayUtil));
        /// <summary>
        /// 统一下单接口
        /// </summary>
        /// <param name="order">支付单</param>
        /// <param name="account">支付账户</param>
        /// <param name="openid">用户在公众号下的openid(如果支付方式为JSAPI则必传)</param>
        /// <returns></returns>
        public static async Task<Tuple<AllInPayUnifiedResponse, string>> UnifiedOrder(PaymentOrder order, AllInPayAccount account, string openid)
        {
            string allInPayUrl = "apiweb/unitorder/pay";
            order.PayAccountVersion = account.Version;

            var request = new AllInPayUnifiedRequest(order, account, openid);
            request.Sign = MakeSign(request, account.PayKey);
            var content = AllInPayDataBuilder.ToUrlData(request);
            var result = await PostAsync<AllInPayUnifiedResponse>(content, allInPayUrl);
            return new Tuple<AllInPayUnifiedResponse, string>(result, content);
        }
        /// <summary>
        /// 订单查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<AllInPayTradeQueryResponse> OrderQuery(PaymentOrder order, AllInPayAccount account)
        {
            string allInPayQueryUrl = "apiweb/unitorder/query";
            var request = new AllInPayQueryRequest(order, account);
            request.Sign = MakeSign(request, account.PayKey);
            var content = AllInPayDataBuilder.ToUrlData(request);
            var result = await PostAsync<AllInPayTradeQueryResponse>(content, allInPayQueryUrl);
            return result;
        }

        /// <summary>
        /// 退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<AllInPayRefundResponse> DoRefund(RefundOrder order, AllInPayAccount account)
        {
            string refundUrl = "apiweb/unitorder/refund";
            var logSb = new StringBuilder();
            logSb.AppendLine($"通联支付退款单号：{order.Id},支付单号：{order.PayOrderId}");
            AllInPayRefundRequest request = new AllInPayRefundRequest(order, account);
            request.Sign = MakeSign(request, account.PayKey);
            var content = AllInPayDataBuilder.ToUrlData(request);
            return await PostAsync<AllInPayRefundResponse>(content, refundUrl);
        }

        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<AllInPayTradeQueryResponse> RefundQuery(RefundOrder order, AllInPayAccount account)
        {

            string allInPayRefundQueryUrl = "apiweb/unitorder/query";
            var request = new AllInPayRefundQueryRequest(order, account);
            request.Sign = MakeSign(request, account.PayKey);
            var content = AllInPayDataBuilder.ToUrlData(request);
            return await PostAsync<AllInPayTradeQueryResponse>(content, allInPayRefundQueryUrl);
        }


        /// <summary>
        /// 提交请求
        /// </summary>
        /// <typeparam name="TResponse"></typeparam>
        /// <param name="content"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        static async Task<TResponse> PostAsync<TResponse>(string content, string url) where TResponse : AllInPayBaseResponse
        {
            string requestUrl = AllInPayDomainUrl + url;
            _log.Info($"通联支付请求参数：{content},通联请求地址，{requestUrl}");
            var response = await HttpUtil.PostAsync(content, requestUrl, "application/x-www-form-urlencoded");
            _log.Info("通联支付请求结果" + response);
            var result = JsonConvert.DeserializeObject<TResponse>(response);
            return result;
        }

        /// <summary>
        /// 交易撤销
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<AllInPayCancelResponse> DoCancel(RefundOrder order, AllInPayAccount account)
        {
            string cancelUrl = "apiweb/unitorder/cancel";
            AllInPayCancelRequest request = new AllInPayCancelRequest(order, account);
            request.Sign = MakeSign(request, account.PayKey);
            var content = AllInPayDataBuilder.ToUrlData(request);
            return await PostAsync<AllInPayCancelResponse>(content, cancelUrl);
        }

        /// <summary>
        /// 转出余额查询
        /// </summary>
        /// <returns></returns>
        public static async Task<AllInBalanceQueryResponse> BalanceQuery(AllInPayAccount account, string mchNo)
        {
            AllInPayBaseRequest data = new AllInPayBaseRequest(account) 
            {
                CusId = mchNo
            };
            string url = "https://channel-pay-service/sharing/balanceQuery";
            AllInBaseResponse<AllInBalanceQueryResponse> response = await AllInPayClient<AllInPayBaseRequest, AllInBaseResponse<AllInBalanceQueryResponse>>.PostAsync(data, account, url);
            response.Data.Retcode = response.Code;
            response.Data.Retmsg = response.Msg;
            return response.Data;
        }

        #region 补差相关接口


        #endregion


        #region 分账相关接口


        #endregion

        #region    签名相关


        /// <summary>
        /// 生成签名
        /// </summary>
        /// <param name="t"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string MakeSign(object t, string key)
        {
            var dic = t.GetSignDictionary();

            dic.Add("key", key);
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
            string str = sb.ToString().TrimEnd('&');
            //转url格式
            //string str = sb.ToString();//HttpUtility.UrlEncode(sb.ToString());
            return Md5Sign(str);
        }

        /// <summary>
        /// MD5加密
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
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
        /// <summary>
        /// 验签
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="payKey"></param>
        /// <returns></returns>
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
            //添加支付密钥
            dic.Add("key", payKey);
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
            var makeSign = Md5Sign(signStr);
            return makeSign.Equals(sign);
        }

        #endregion


    }
}
