using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.InJoyPay
{
    /// <summary>
    /// 卓悦汇微信小程序支付退款请求参数
    /// </summary>
    public class InJoyMinPayRefundRequest : InJoyPayBaseRequest
    {
        /// <summary>
        /// 商户订单号，商户的交易订单号
        /// </summary>
        [HttpParam("tranType")]
        [JsonProperty("tranType")]
        public string tranType { get; set; }

        /// <summary>
        /// 商户退款订单号
        /// </summary>
        [HttpParam("orderNo")]
        [JsonProperty("orderNo")]
        public string orderNo { get; set; }

        /// <summary>
        /// 商户原订单号
        /// </summary>
        [HttpParam("srcOrderNo")]
        [JsonProperty("srcOrderNo")]
        public string srcOrderNo { get; set; }

        /// <summary>
        /// 退款金额,分
        /// </summary>
        [HttpParam("orderAmount")]
        [JsonProperty("orderAmount")]
        public string orderAmount { get; set; }

        /// <summary>
        /// 交易时间,yyyyMMddHHmmss
        /// </summary>
        [HttpParam("tranTime")]
        [JsonProperty("tranTime")]
        public string tranTime { get; set; }

        public InJoyMinPayRefundRequest(RefundOrder order, InJoyPayAccount account) : base(account)
        {
            tranType = "WX_PROG_REFUND";
            orderNo = order.Id;
            tranTime = order.CreateTime.ToString("yyyyMMddHHmmss");
            orderAmount = Convert.ToInt64(order.RefundAmount * 100).ToString();
            srcOrderNo = order.PayOrderId;
        }
    }
}
