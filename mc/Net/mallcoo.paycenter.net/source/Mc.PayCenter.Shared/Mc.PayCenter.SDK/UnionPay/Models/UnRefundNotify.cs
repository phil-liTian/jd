using System;
using System.Globalization;
using Mc.PayCenter.SDK.McNotify;

namespace Mc.PayCenter.SDK.UnionPay
{
    public class UnRefundNotify : UnionPayRequestBase, IRefundNotify
    {
        [HttpParam("signPubKeyCert")]
        public string SignPubKeyCert { get; set; }
        [HttpParam("orderId")]
        public string OrderId { get; set; }
        [HttpParam("currencyCode")]
        public string CurrencyCode { get; set; }
        [HttpParam("txnAmt")]
        public int TxnAmt { get; set; }
        [HttpParam("txnTime")]
        public string TxnTime { get; set; }
        [HttpParam("reqReserved")]
        public string ReqReserved { get; set; }
        [HttpParam("origQryId")]
        public string OrigQryId { get; set; }
        [HttpParam("queryId")]
        public string QueryId { get; set; }
        [HttpParam("traceNo")]
        public string TraceNo { get; set; }
        [HttpParam("traceTime")]
        public string TraceTime { get; set; }
        [HttpParam("settleDate")]
        public string SettleDate { get; set; }
        [HttpParam("settleCurrencyCode")]
        public string SettleCurrencyCode { get; set; }
        [HttpParam("settleAmt")]
        public int SettleAmt { get; set; }
        [HttpParam("respCode")]
        public string RespCode { get; set; }
        [HttpParam("respMsg")]
        public string RespMsg { get; set; }
        [HttpParam("acqInsCode")]
        public string AcqInsCode { get; set; }
        public RefundNotify ToNotify()
        {
            var notify = new RefundNotify
            {
                AppId = MerId,
                RefundAmount = (decimal)(TxnAmt / 100.00),
                RefundNo = QueryId,
                TransactionId = QueryId,
            };
            DateTime endTime;
            if (DateTime.TryParseExact(TxnTime, "yyyyMMddHHmmss", CultureInfo.CurrentCulture, DateTimeStyles.None, out endTime))
            {
                notify.TimeEnd = endTime;
            }
            return notify;
        }
    }
}
