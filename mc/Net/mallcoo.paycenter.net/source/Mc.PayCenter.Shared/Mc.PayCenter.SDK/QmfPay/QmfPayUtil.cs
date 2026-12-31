using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 银联商务全民付移动支付
    /// </summary>
    public class QmfPayUtil
    {
        //全民付移动支付站点地址
        static readonly string QmfDomainUrl = Util.GlobalConfigContainerUtil.Instance().QmfDomainUrl;
        //日志
        static Log _log = new Log(nameof(QmfPayUtil));

        /// <summary>
        /// 全民付小程序支付统一下单接口
        /// </summary>
        /// <param name="order">支付单</param>
        /// <param name="account">支付账户</param>
        /// <param name="openid"></param>
        /// <returns></returns>
        public static async Task<QmfExcuteResult> QmfMinUnifiedOrder(PaymentOrder order, QmfPayAccount account, string openId)
        {
            string path = "/v1/netpay/wx/unified-order";
            //拼接请求地址
            string QmfPayUrl = QmfDomainUrl + path;
            order.PayAccountVersion = account.Version;
            //获取请求参数
            var request = new QmfPayRequest(order, account);
            QmfExcuteResult result = new QmfExcuteResult();
            request.SubOpenId = openId;
            //设置信息
            result.RequestInfo = JsonConvert.SerializeObject(request);
            result.ResponseInfo = await PostAsync(request, QmfPayUrl, account);
            return result;
        }

        /// <summary>
        /// 订单查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<QmfExcuteResult> OrderQuery(PaymentOrder order, QmfPayAccount account)
        {
            QmfExcuteResult result = new QmfExcuteResult();
            string path = "/v1/netpay/query";
            //拼接请求地址
            string QmfQueryUrl = QmfDomainUrl + path;
            var request = new QmfQueryRequest(order, account);
            //设置信息
            result.RequestInfo = JsonConvert.SerializeObject(request);
            result.ResponseInfo = await PostAsync(request, QmfQueryUrl, account);
            return result;
        }

        /// <summary>
        /// 退款请求
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<QmfExcuteResult> Refund(RefundOrder order, QmfPayAccount account, PaymentOrder paymentOrder)
        {
            QmfExcuteResult result = new QmfExcuteResult();
            string path = "/v1/netpay/refund";
            //拼接请求地址
            string QmfRefundUrl = QmfDomainUrl + path;
            //加载数据
            var request = new QmfRefundRequest(order, paymentOrder, account);
            //设置信息
            result.RequestInfo = JsonConvert.SerializeObject(request);
            result.ResponseInfo = await PostAsync(request, QmfRefundUrl, account);
            return result;
        }
        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<QmfExcuteResult> RefundQuery(RefundOrder order, QmfPayAccount account)
        {
            QmfExcuteResult result = new QmfExcuteResult();
            string path = "/v1/netpay/refund-query";
            //拼接请求地址
            string QmfRefundQueryUrl = QmfDomainUrl + path;
            //加载数据
            var request = new QmfRefundQueryRequest(order, account);
            //设置信息
            result.RequestInfo = JsonConvert.SerializeObject(request);
            result.ResponseInfo = await PostAsync(request, QmfRefundQueryUrl, account);
            return result;
        }


        /// <summary>
        /// Post异步请求
        /// </summary>
        /// <param name="request"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        static async Task<string> PostAsync(QmfRequestBase request, string url, QmfPayAccount account)
        {
            var jSetting = new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore };
            var content = JsonConvert.SerializeObject(request, Formatting.Indented, jSetting);
            //获取sha256签名
            string sha256Sign = SHA256Sign(content, Encoding.UTF8);
            //随机字符串
            string nonce = Guid.NewGuid().ToString("n");
            //时间戳
            var timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            //获取待签名字符串
            string waitSignStr = account.AppID + timestamp + nonce + sha256Sign;
            //获取签名字符串
            string signature = HmacSha256Sign(waitSignStr, account.AppKey);
            //授权内容
            string auth = $"AppId=\"{account.AppID}\",Timestamp=\"{timestamp}\",Nonce=\"{nonce}\",Signature=\"{signature}\"";
            //认证内容值
            string value = $"OPEN-BODY-SIG {auth}";
            //日志
            _log.Info("全民付移动支付Post URL:{0}", url);
            _log.Info("全民付移动支付Post请求:{0}", content);
            _log.Info("全民付移动支付认证内容:{0}", value);
            var response = await QmfPayClient.PostAsyncWithHeader(value, url, content);
            _log.Info("全民付移动支付Post结果:{0}", response);
            return response;
        }



        #region 加签验签相关

        /// <summary>
        /// 验签
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="payKey"></param>
        /// <returns></returns>
        public static bool ValidateSign(string notify, string payKey)
        {
            //签名
            string sign = "";
            //签名类型
            string signType = "";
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
                if (key == "signType")
                {
                    signType = value;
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
            var signStr = sb.ToString().TrimEnd('&') + payKey;
            var makeSign = "";
            //判断签名类型
            if (signType == "MD5")
            {
                makeSign = Md5Sign(signStr);
            }
            else
            {
                //验签转为大写
                makeSign = SHA256Sign(signStr, Encoding.UTF8).ToUpper();
            }
            return makeSign.Equals(sign);
        }
        /// <summary>
        /// Md5加密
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
        /// SHA256加密
        /// </summary>
        /// <param name="content"></param>
        /// <param name="encode"></param>
        /// <returns></returns>
        private static string SHA256Sign(string content, Encoding encode)
        {
            try
            {
                SHA256 sha256 = new SHA256CryptoServiceProvider();
                byte[] retVal = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(content));
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < retVal.Length; i++)
                {
                    sb.Append(retVal[i].ToString("x2"));
                }
                return sb.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception("SHA256加密出错：" + ex.Message);
            }
        }
        /// <summary>
        /// HmacSha256Sign加密
        /// </summary>
        /// <param name="message"></param>
        /// <param name="secret"></param>
        /// <returns></returns>
        private static string HmacSha256Sign(string message, string secret = "")
        {
            secret = secret ?? "";
            var encoding = new System.Text.UTF8Encoding();
            byte[] keyByte = encoding.GetBytes(secret);
            byte[] messageBytes = encoding.GetBytes(message);
            using (var hmacsha256 = new HMACSHA256(keyByte))
            {
                byte[] hashmessage = hmacsha256.ComputeHash(messageBytes);
                StringBuilder displayString = new StringBuilder();

                return Convert.ToBase64String(hashmessage);
            }
        }
        #endregion

    }
}
