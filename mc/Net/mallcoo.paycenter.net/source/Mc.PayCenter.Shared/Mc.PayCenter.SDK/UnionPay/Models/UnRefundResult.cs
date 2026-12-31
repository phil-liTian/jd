namespace Mc.PayCenter.SDK.UnionPay
{
    public class UnRefundResult : UnionPayRequestBase
    {
        [HttpParam("signPubKeyCert")]
        public string SignPubKeyCert { get; set; }
        [HttpParam("orderId")]
        public string OrderId { get; set; }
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
        [HttpParam("respCode")]
        public string RespCode { get; set; }
        [HttpParam("respMsg")]
        public string RespMsg { get; set; }
        [HttpParam("acqInsCode")]
        public string AcqInsCode { get; set; }
    }
}
