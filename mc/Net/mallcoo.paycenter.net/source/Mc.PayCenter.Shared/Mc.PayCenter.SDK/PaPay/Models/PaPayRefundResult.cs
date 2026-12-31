namespace Mc.PayCenter.SDK.PaPay.Models
{
    public class PaPayRefundResult : PaPayBase
    {
        [HttpParam("transType")]
        public string TransType { get; set; }
        [HttpParam("respCode")]
        public string RespCode { get; set; }
        [HttpParam("respMsg")]
        public string RespMsg { get; set; }
        [HttpParam("mercOrderNo")]
        public string MercOrderNo { get; set; }
        [HttpParam("orderTraceNo")]
        public string OrderTraceNo { get; set; }
        [HttpParam("merReserved")]
        public string MerReserved { get; set; }
    }
}
