using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 银联商务全民付微信公众号支付下单请求参数
    /// </summary>
    public class QmfWxPayUnifiedRequest : QmfWxRequestBase
    {
        /// <summary>
        /// 商户订单号min = 6max = 32
        /// </summary>
        [HttpParam("merOrderId")]
        [JsonProperty("merOrderId")]
        public string MerOrderId { get; set; }

        /// 商户附加数据max = 255
        /// </summary>
        [HttpParam("attachedData")]
        [JsonProperty("attachedData")]
        public string AttachedData { get; set; }

        [HttpParam("expireTime")]
        [JsonProperty("expireTime")]
        public string ExpireTime { get; set; }

        /// <summary>
        /// 账单描述max = 255
        /// </summary>
        [HttpParam("orderDesc")]
        [JsonProperty("orderDesc")]
        public string OrderDes { get; set; }

        /// <summary>
        /// 支付总金额，单位分
        /// </summary>
        [HttpParam("totalAmount")]
        [JsonProperty("totalAmount")]
        public int TotalAmount { get; set; }

        /// <summary>
        /// 支付结果通知地址
        /// </summary>
        [HttpParam("notifyUrl")]
        [JsonProperty("notifyUrl")]
        public string NotifyUrl { get; set; }
        /// <summary>
        /// 网页跳转地址
        /// </summary>
        [HttpParam("returnUrl")]
        [JsonProperty("returnUrl")]
        public string ReturnUrl { get; set; }

        /// <summary>
        /// 微信子商户appId(max =32)
        /// </summary>
        [HttpParam("subAppId")]
        [JsonProperty("subAppId")]
        public string SubAppId { get; set; }
        /// <summary>
        /// 用户子标识（微信必传，自行调用微信平台接口获取）
        /// </summary>
        [HttpParam("subOpenId")]
        [JsonProperty("subOpenId")]
        public string SubOpenId { get; set; }
        /// <summary>
        /// 交易类型(必传)
        /// </summary>
        [HttpParam("tradeType")]
        [JsonProperty("tradeType")]
        public string TradeType { get; set; }

        public QmfWxPayUnifiedRequest(PaymentOrder order, QmfWxPayAccount account) : base(account)
        {
            MsgId = order.Id;
            //银联商户订单号最长长度为32
            MerOrderId = account.MsgSrcId + order.Id;
            InstMid = account.InstMid;
            AttachedData = account.Version.ToString();
            OrderDes = order.OrderDes;
            //OriginalAmount = (int)(order.Amount * 100);
            TotalAmount = (int)(order.Amount * 100);
            NotifyUrl = Util.GlobalConfigContainerUtil.QmfWxNotifyUrl;
            ReturnUrl = order.ReturnUrl;
            ExpireTime = order.ExpireTime.ToString("yyyy-MM-dd HH:mm:ss");

            SubAppId = account.WxAppID;
            TradeType = "JSAPI";
        }
    }
}
