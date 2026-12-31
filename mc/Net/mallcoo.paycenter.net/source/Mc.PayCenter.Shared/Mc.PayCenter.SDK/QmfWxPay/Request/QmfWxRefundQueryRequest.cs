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
    /// 银联商务全民付微信公众号支付查询退款参数
    /// </summary>
    public class QmfWxRefundQueryRequest: QmfWxRequestBase
    {
        /// <summary>
        ///商户订单号
        /// </summary>
        [HttpParam("merOrderId")]
        [JsonProperty("merOrderId")]
        public string MerOrderId { get; set; }

        public QmfWxRefundQueryRequest(RefundOrder order, QmfWxPayAccount account) : base(account)
        {
            MerOrderId = account.MsgSrcId + order.Id;
        }
    }
}
