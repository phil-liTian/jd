using System;
using System.Globalization;
using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;

namespace Mc.PayCenter.SDK.UnionPay
{
    public class UnPayQueryResult:UnionPayRequestBase,IPayNotify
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
        [HttpParam("payType")]
        public string PayType { get; set; }
        [HttpParam("accNo")]
        public string AccNo { get; set; }
        [HttpParam("payCardType")]
        public string PayCardType { get; set; }
        [HttpParam("reqReserved")]
        public string ReqReserved { get; set; }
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
        [HttpParam("exchangeRate")]
        public string ExchangeRate { get; set; }
        [HttpParam("exchangeDate")]
        public string ExchangeDate { get; set; }
        [HttpParam("respCode")]
        public string RespCode { get; set; }
        [HttpParam("respMsg")]
        public string RespMsg { get; set; }
        [HttpParam("payCardNo")]
        public string PayCardNo { get; set; }
        [HttpParam("payCardIssueName")]
        public string PayCardIssueName { get; set; }
        [HttpParam("acqInsCode")]
        public string AcqInsCode { get; set; }
        [HttpParam("origRespCode")]
        public string OrigRespCode { get; set; }
        [HttpParam("origRespMsg")]
        public string OrigRespMsg { get; set; }
      
        public PaymentNotify ToPaymentNotify(int channel)
        {
            var notify = new PaymentNotify
            {
                AccountVersion = 0,
                Buyer = PayCardIssueName,
                Channel = channel,
                OutTradeNo = OrderId,
                SellerId = AccNo,
                TimeEnd = DateTime.Now,
                TradeState = RespCode,
                TransactionId = QueryId,
            };
            int version;
            if (int.TryParse(ReqReserved, out version))
                notify.AccountVersion = version;
            DateTime endTime;
            if (DateTime.TryParseExact(TxnTime, "yyyyMMddHHmmss", CultureInfo.CurrentCulture, DateTimeStyles.None, out endTime))
            {
                notify.TimeEnd = endTime;
            }
            return notify;
        }

        public int GetAccountVersion()
        {
            throw new NotImplementedException();
        }

        public string GetOutTradeNo()
        {
            throw new NotImplementedException();
        }

        public decimal GetAmount()
        {
            throw new NotImplementedException();
        }
    }
}
