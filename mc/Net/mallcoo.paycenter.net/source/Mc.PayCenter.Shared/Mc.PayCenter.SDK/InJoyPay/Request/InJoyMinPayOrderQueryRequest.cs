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
    /// 卓悦汇微信小程序支付订单查询请求参数
    /// </summary>
    public class InJoyMinPayOrderQueryRequest: InJoyPayBaseRequest
    {
        /// <summary>
        /// 商户订单号，商户的交易订单号
        /// </summary>
        [HttpParam("tranType")]
        [JsonProperty("tranType")]
        public string tranType { get; set; }

        /// <summary>
        /// 商户订单号
        /// </summary>
        [HttpParam("orderNo")]
        [JsonProperty("orderNo")]
        public string orderNo { get; set; }

        public InJoyMinPayOrderQueryRequest(PaymentOrder order, InJoyPayAccount account) : base(account)
        {
            tranType = "ORDER_QUERY";
            orderNo = order.Id;
        }
    }
}
