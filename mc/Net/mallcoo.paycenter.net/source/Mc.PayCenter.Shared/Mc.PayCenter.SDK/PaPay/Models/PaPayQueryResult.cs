using System;
using System.Globalization;
using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;

namespace Mc.PayCenter.SDK.PaPay.Models
{
    public class PaPayQueryResult : PaPayBase, IPayNotify, IRefundNotify
    {
        [HttpParam("transType")]
        public string TransType { get; set; }
        [HttpParam("merchantId")]
        public string MerchantId { get; set; }
        [HttpParam("platMerchantId")]
        public string PlatMerchantId { get; set; }
        [HttpParam("mercOrderNo")]
        public string MercOrderNo { get; set; }
        [HttpParam("orderTraceNo")]
        public string OrderTraceNo { get; set; }
        [HttpParam("origMercOrderNo")]
        public string OrigMercOrderNo { get; set; }
        [HttpParam("origOrderTraceNo")]
        public string OrigOrderTraceNo { get; set; }
        [HttpParam("origTransType")]
        public string OrigTransType { get; set; }
        [HttpParam("respCode")]
        public string RespCode { get; set; }
        [HttpParam("respMsg")]
        public string RespMsg { get; set; }
        [HttpParam("respTime")]
        public string RespTime { get; set; }
        [HttpParam("orderStatus")]
        public string OrderStatus { get; set; }
        [HttpParam("backEndUrl")]
        public string BackEndUrl { get; set; }
        [HttpParam("frontEndUrl")]
        public string FrontEndUrl { get; set; }
        [HttpParam("cancelUrl")]
        public string CancelUrl { get; set; }
        [HttpParam("orderTime")]
        public string OrderTime { get; set; }
        [HttpParam("sameOrderFlag")]
        public string SameOrderFlag { get; set; }
        [HttpParam("merchantTransDesc")]
        public string MerchantTransDesc { get; set; }
        [HttpParam("language")]
        public string Language { get; set; }
        [HttpParam("orderAmount")]
        public int OrderAmount { get; set; }
        [HttpParam("orderCurrency")]
        public string OrderCurrency { get; set; }
        [HttpParam("distributeInfo")]
        public string DistributeInfo { get; set; }
        [HttpParam("token")]
        public string Token { get; set; }
        [HttpParam("customerMerchantId")]
        public string CustomerMerchantId { get; set; }
        [HttpParam("customerPAFId")]
        public string CustomerPAFId { get; set; }
        [HttpParam("customerName")]
        public string CustomerName { get; set; }
        [HttpParam("customerIdType")]
        public string CustomerIdType { get; set; }

        [HttpParam("customerIdNo")]
        public string CustomerIdNo { get; set; }
        [HttpParam("specifiedPayType")]
        public string SpecifiedPayType { get; set; }
        [HttpParam("specifiedBankNumber")]
        public string SpecifiedBankNumb { get; set; }
        [HttpParam("transTimeout")]
        public string TransTimeout { get; set; }
        [HttpParam("antiPhishingTimeStamp")]
        public string AntiPhishingTimeStamp { get; set; }
        [HttpParam("customerIp")]
        public string CustomerIp { get; set; }
        [HttpParam("customerRefer")]
        public string CustomerRefer { get; set; }
        [HttpParam("mercRetrunPara")]
        public string MercRetrunPara { get; set; }
        [HttpParam("businessScene")]
        public string BusinessScene { get; set; }
        [HttpParam("mercNotifyExt")]
        public string MercNotifyExt { get; set; }
        [HttpParam("merReserved")]
        public string MerReserved { get; set; }
        [HttpParam("merReserved2")]
        public string MerReserved2 { get; set; }
        [HttpParam("orderCompleteTime")]
        public string OrderCompleteTime { get; set; }

        public PaymentNotify ToPaymentNotify(int channel)
        {
            var notify = new PaymentNotify
            {
                Channel = channel,
                OutTradeNo = MercOrderNo,
                TransactionId = OrderTraceNo,
                TradeState = OrderStatus,
                Buyer = CustomerPAFId,
            };
            int accountVersion;
            if (int.TryParse(MerReserved, out accountVersion))
                notify.AccountVersion = accountVersion;
            DateTime payTime;
            if (DateTime.TryParseExact(OrderCompleteTime, "yyyyMMddHHmmss", CultureInfo.CurrentCulture, DateTimeStyles.None, out payTime))
                notify.TimeEnd = payTime;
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

        public RefundNotify ToNotify()
        {
            var notify = new RefundNotify
            {
                RefundNo = OrderTraceNo,
                TransactionId = OrigOrderTraceNo,
                Buyer = CustomerPAFId,
            };
            notify.RefundAmount = OrderAmount / 100.00m;
            DateTime payTime;
            if (DateTime.TryParseExact(OrderCompleteTime, "yyyyMMddHHmmss", CultureInfo.CurrentCulture, DateTimeStyles.None, out payTime))
                notify.TimeEnd = payTime;
            return notify;
        }
    }
}
