using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AllInPay
{
    /// <summary>
    /// 通联支付统一下单请求
    /// </summary>
    public class AllInPayUnifiedRequest : AllInPayBaseRequest
    {
        /// <summary>
        /// 交易金额,单位为分
        /// </summary>
        [HttpParam("trxamt")]
        [JsonProperty("trxamt")]
        public int Trxamt { get; set; }

        /// <summary>
        /// 商户交易单号
        /// </summary>
        [HttpParam("reqsn")]
        [JsonProperty("reqsn")]
        public string Reqsn { get; set; }

        /// <summary>
        /// 交易方式
        /// </summary>
        [HttpParam("paytype")]
        [JsonProperty("paytype")]
        public string Paytype { get; set; }

        /// <summary>
        /// 随机字符串,商户自行生成的随机字符串
        /// </summary>
        [HttpParam("randomstr")]
        [JsonProperty("randomstr")]
        public string Randomstr { get; set; }

        /// <summary>
        /// 订单标题
        /// </summary>
        [HttpParam("body")]
        [JsonProperty("body")]
        public string Body { get; set; }

        /// <summary>
        /// 订单标题
        /// </summary>
        [HttpParam("notify_url")]
        [JsonProperty("notify_url")]
        public string Notify_url { get; set; }

        /// <summary>
        /// 微信子appid
        /// </summary>
        [HttpParam("sub_appid")]
        [JsonProperty("sub_appid")]
        public string Sub_appid { get; set; }

        /// <summary>
        /// 支付平台用户标识
        /// </summary>
        [HttpParam("acct")]
        [JsonProperty("acct")]
        public string Acct { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [HttpParam("remark")]
        [JsonProperty("remark")]
        public string Remark { get; set; }

        /// <summary>
        /// 有效时间
        /// </summary>
        [HttpParam("validtime")]
        [JsonProperty("validtime")]
        public string Validtime { get; set; }
        /// <summary>
        /// 支付限制
        /// </summary>
        [HttpParam("limit_pay")]
        [JsonProperty("limit_pay")]
        public string Limit_pay { get; set; }

        /// <summary>
        /// 订单优惠标识
        /// </summary>
        [HttpParam("goods_tag")]
        [JsonProperty("goods_tag")]
        public string Goods_tag { get; set; }


        /// <summary>
        /// 优惠信息
        /// </summary>
        [HttpParam("benefitdetail")]
        [JsonProperty("benefitdetail")]
        public string Benefitdetail { get; set; }

        /// <summary>
        /// 渠道门店编号
        /// </summary>
        [HttpParam("chnlstoreid")]
        [JsonProperty("chnlstoreid")]
        public string Chnlstoreid { get; set; }

        /// <summary>
        /// 门店号
        /// </summary>
        [HttpParam("subbranch")]
        [JsonProperty("subbranch")]
        public string Subbranch { get; set; }

        /// <summary>
        /// 拓展参数
        /// </summary>
        [HttpParam("extendparams")]
        [JsonProperty("extendparams")]
        public string Extendparams { get; set; }

        /// <summary>
        /// 终端ip
        /// </summary>
        [HttpParam("cusip")]
        [JsonProperty("cusip")]
        public string Cusip { get; set; }

        /// <summary>
        /// 支付完成跳转
        /// </summary>
        [HttpParam("front_url")]
        [JsonProperty("front_url")]
        public string Front_url { get; set; }

        /// <summary>
        /// 证件号
        /// </summary>
        [HttpParam("idno")]
        [JsonProperty("idno")]
        public string IdNo { get; set; }

        /// <summary>
        /// 付款人真实姓名
        /// </summary>
        [HttpParam("truename")]
        [JsonProperty("truename")]
        public string Truename { get; set; }
        /// <summary>
        /// 分账信息
        /// </summary>
        [HttpParam("asinfo")]
        [JsonProperty("asinfo")]
        public string Asinfo { get; set; }

        /// <summary>
        /// 花呗分期
        /// </summary>
        [HttpParam("fqnum")]
        [JsonProperty("fqnum")]
        public string Fqnum { get; set; }

        /// <summary>
        /// 签名方式
        /// </summary>
        [HttpParam("signtype")]
        [JsonProperty("signtype")]
        public string Signtype { get; set; }

        public AllInPayUnifiedRequest(PaymentOrder order, AllInPayAccount account, string openid) : base(account)
        {
            var now = System.DateTime.Now;

            
            Notify_url = Util.GlobalConfigContainerUtil.Instance().AllInPayNoticeUrl;
            Paytype = "W02";
            Signtype = "MD5";
            Front_url = "https://wg.allinpayhb.com/wscoupon-web/backShop.html";
            Validtime = Math.Floor((order.ExpireTime - now).TotalMinutes + 1).ToString();
            Randomstr = Guid.NewGuid().ToString("N");   //32位字符串
            Reqsn = order.Id;
            Trxamt= (int)(order.Amount * 100);
            Sub_appid = account.WxAppId;
            Acct = openid;
            Remark = account.Version.ToString();
            Body = order.OrderDes;
        }
    }
}
