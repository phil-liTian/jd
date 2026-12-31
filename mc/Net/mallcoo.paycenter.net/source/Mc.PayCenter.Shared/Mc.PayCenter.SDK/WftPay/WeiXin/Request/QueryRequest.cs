using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;

namespace Mc.PayCenter.SDK.WftPay.WeiXin.Request
{
    /// <summary>
    /// 订单查询请求参数
    /// </summary>
    public class QueryRequest:RequestBase
    {
        /// <summary>
        /// 商户系统内部的订单号, out_trade_no和transaction_id至少一个必填，同时存在时transaction_id优先
        /// </summary>
        [HttpParam("out_trade_no")]
        public string OutTradeNo { get; set; }
        /// <summary>
        /// 平台交易号, out_trade_no和transaction_id至少一个必填，同时存在时transaction_id优先
        /// </summary>
        [HttpParam("transaction_id")]
        public string TransactionId { get; set; }

        public QueryRequest(PaymentOrder order, WftWxAccount account) : base(account, "unified.trade.query")
        {
            OutTradeNo = order.Id;
        }
    }
}
