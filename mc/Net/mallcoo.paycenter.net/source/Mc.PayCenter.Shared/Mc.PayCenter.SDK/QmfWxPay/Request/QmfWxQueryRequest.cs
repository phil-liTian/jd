using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 全民付微信公众号查询请求
    /// </summary>
    public class QmfWxQueryRequest: QmfWxRequestBase
    {
        /// <summary>
        ///商户订单号
        /// </summary>
        [HttpParam("merOrderId")]
        [JsonProperty("merOrderId")]
        public string MerOrderId { get; set; }
        /// <summary>
        ///支付订单号
        /// </summary>
        [HttpParam("targetOrderId")]
        [JsonProperty("targetOrderId")]
        public string TargetOrderId { get; set; }


        public QmfWxQueryRequest(PaymentOrder order, QmfWxPayAccount account) : base(account)
        {
            MerOrderId = account.MsgSrcId + order.Id;
        }
    }
}
