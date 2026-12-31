using Mc.PayCenter.Entity;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 江苏银行下单参数
    /// </summary>
    public class JsbPayRequest: JsbPayRequestBase
    {
        /// <summary>
        /// 接口名称
        /// </summary>
        [HttpParam("service")]
        [JsonProperty("service")]
        public string service { get; set; }

        /// <summary>
        /// 商户订单号--32位，每次下单请求确保在商户系统唯一
        /// </summary>
        [HttpParam("outTradeNo")]
        [JsonProperty("outTradeNo")]
        public string outTradeNo { get; set; }
        /// <summary>
        /// 总金额--元
        /// </summary>
        [HttpParam("totalFee")]
        [JsonProperty("totalFee")]
        public string totalFee { get; set; }


        /// <summary>
        /// 支付链接有效时间--单位为分钟，默认2分钟 ,最长时间不超过1天
        /// </summary>
        [HttpParam("validTime")]
        [JsonProperty("validTime")]
        public string validTime { get; set; }

        /// <summary>
        /// 交易通知地址
        /// </summary>
        [HttpParam("backUrl")]
        [JsonProperty("backUrl")]
        public string backUrl { get; set; }

        /// <summary>
        /// 商品名称,推送的支付结果通知,订单查询接口也会返回该字段
        /// </summary>
        [HttpParam("proInfo")]
        [JsonProperty("proInfo")]
        public string proInfo { get; set; }
        /// <summary>
        /// 附加信息
        /// </summary>
        [HttpParam("attach")]
        [JsonProperty("attach")]
        public string attach { get; set; }

        /// <summary>
        ///门店编号
        /// </summary>
        [HttpParam("shopId")]
        [JsonProperty("shopId")]
        public string shopId { get; set; }

        /// <summary>
        /// 操作员,可以为操作员手机号，不填默认为商户号
        /// </summary>
        [HttpParam("operatorId")]
        [JsonProperty("operatorId")]
        public string operatorId { get; set; }
        /// <summary>
        /// 备用字段1,公众号appid
        /// </summary>
        [HttpParam("extfld1")]
        [JsonProperty("extfld1")]
        public string extfld1 { get; set; }
        /// <summary>
        /// 备用字段2
        /// </summary>
        [HttpParam("extfld2")]
        [JsonProperty("extfld2")]
        public string extfld2 { get; set; }
        /// <summary>
        /// 备用字段3
        /// </summary>
        [HttpParam("extfld3")]
        [JsonProperty("extfld3")]
        public string extfld3 { get; set; }

        /// <summary>
        /// 加载数据
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        public JsbPayRequest(PaymentOrder order, JsbPayAccount account) : base(account)
        {

            var now = System.DateTime.Now;

            service = "atPay";
            outTradeNo = order.Id;
            totalFee = order.Amount.ToString();
            validTime = Math.Floor((order.ExpireTime - now).TotalMinutes + 1).ToString();
            backUrl= Util.GlobalConfigContainerUtil.JsbNotifyUrl + "?id=" + order.Id +"_"+account.Version;
            extfld1 = account.WxAppId;
            attach = "";
            shopId = "";
            extfld2 = "";
            extfld3 = "";
            operatorId = "";
            attach = order.Body;
        }
    }
}
