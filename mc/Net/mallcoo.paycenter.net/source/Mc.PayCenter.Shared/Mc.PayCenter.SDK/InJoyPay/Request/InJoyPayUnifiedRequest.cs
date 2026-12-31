using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.InJoyPay
{
    /// <summary>
    /// 统一下单请求参数
    /// </summary>
    public class InJoyPayUnifiedRequest: InJoyPayBaseRequest
    {
        /// <summary>
        /// 商户订单号，32位
        /// </summary>
        [HttpParam("orderNo")]
        [JsonProperty("orderNo")]
        public string orderNo { get; set; }
        /// <summary>
        /// 交易类型
        /// </summary>
        [HttpParam("tranType")]
        [JsonProperty("tranType")]
        public string tranType { get; set; }

        /// <summary>
        /// 交易时间，yyyyMMddHHmmss
        /// </summary>
        [HttpParam("tranTime")]
        [JsonProperty("tranTime")]
        public string tranTime { get; set; }

        /// <summary>
        /// 金额,单位为分
        /// </summary>
        [HttpParam("orderAmount")]
        [JsonProperty("orderAmount")]
        public int orderAmount { get; set; }

        /// <summary>
        /// 通知地址
        /// </summary>
        [HttpParam("notifyUrl")]
        [JsonProperty("notifyUrl")]
        public string notifyUrl { get; set; }
        /// <summary>
        /// 订单标题
        /// </summary>
        [HttpParam("body")]
        [JsonProperty("body")]
        public string body { get; set; }
        /// <summary>
        /// 用户标识
        /// </summary>
        [HttpParam("userNo")]
        [JsonProperty("userNo")]
        public string userNo { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [HttpParam("remark")]
        [JsonProperty("remark")]
        public string remark { get; set; }

        /// <summary>
        /// 过期时间,单位为分数
        /// </summary>
        [HttpParam("expire")]
        [JsonProperty("expire")]
        public string expire { get; set; }

        /// <summary>
        /// 微信appid
        /// </summary>
        [HttpParam("subAppId")]
        [JsonProperty("subAppId")]
        public string subAppId { get; set; }
        /// <summary>
        /// 自定义订单号,可填写商户业务订单号
        /// </summary>
        [HttpParam("customOrderNo")]
        [JsonProperty("customOrderNo")]
        public string customOrderNo { get; set; }

        /// <summary>
        /// 终端号
        /// </summary>
        [HttpParam("sn")]
        [JsonProperty("sn")]
        public string sn { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        [HttpParam("systemNo")]
        [JsonProperty("systemNo")]
        public string systemNo { get; set; }

        /// <summary>
        /// 拓展参数
        /// </summary>
        [HttpParam("extInfo")]
        [JsonProperty("extInfo")]
        public string extInfo { get; set; } 
        /// <summary>
        /// 加载请求参数
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="openid"></param>
        public InJoyPayUnifiedRequest(PaymentOrder order, InJoyPayAccount account, string openid) : base(account)
        {
            var now = System.DateTime.Now;
            notifyUrl = Util.GlobalConfigContainerUtil.Instance().InJoyWxminPayNoticeUrl + "/" + order.Id + "/" + account.Version;
            tranType = "WX_PROG";
            expire = Math.Floor((order.ExpireTime - now).TotalMinutes + 1).ToString();
            orderNo = order.Id;
            customOrderNo = order.Id;
            orderAmount = (int)(order.Amount * 100);
            userNo = openid;
            remark = account.Version.ToString();
            body = order.OrderDes;
            tranTime = now.ToString("yyyyMMddHHmmss");
            subAppId = account.AppId;
        }
    }
}
