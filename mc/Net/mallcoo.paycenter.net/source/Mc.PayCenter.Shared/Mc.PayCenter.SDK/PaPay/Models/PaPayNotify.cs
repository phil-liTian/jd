using System;
using System.Globalization;
using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;

namespace Mc.PayCenter.SDK.PaPay.Models
{
    public class PaPayNotify : PaPayBase, IPayNotify
    {
        [HttpParam("notifyId")]
        public string NotifyId { get; set; }
        [HttpParam("notifyType")]
        public string NotifyType { get; set; }
        [HttpParam("notifyTime")]
        public string NotifyTime { get; set; }
        [HttpParam("merchantId")]
        public string MerchantId { get; set; }
        [HttpParam("mercOrderNo")]
        public string MercOrderNo { get; set; }
        [HttpParam("orderTraceNo")]
        public string OrderTraceNo { get; set; }
        [HttpParam("orderCreateTime")]
        public string OrderCreateTime { get; set; }
        [HttpParam("orderPayTime")]
        public string OrderPayTime { get; set; }
        [HttpParam("orderCloseTime")]
        public string OrderCloseTime { get; set; }
        [HttpParam("orderTime")]
        public string OrderTime { get; set; }
        [HttpParam("platMerchantId")]
        public string PlatMerchantId { get; set; }
        [HttpParam("orderAmount")]
        public int OrderAmount { get; set; }
        [HttpParam("orderCurrency")]
        public string OrderCurrency { get; set; }
        [HttpParam("mercRetrunPara")]
        public string MercRetrunPara { get; set; }
        [HttpParam("errCode")]
        public string ErrCode { get; set; }
        [HttpParam("errMsg")]
        public string ErrMsg { get; set; }
        [HttpParam("mercNotifyExt")]
        public string MerNotifyExt { get; set; }
        [HttpParam("retReserved")]
        public string RetReserved { get; set; }

        public PaymentNotify ToPaymentNotify(int channel)
        {
            var notify = new PaymentNotify
            {
                Channel = channel,
                OutTradeNo = MercOrderNo,
                TransactionId = OrderTraceNo,
                TradeState = NotifyType,
                Buyer = "",
            };
            DateTime payTime;
            if (DateTime.TryParseExact(OrderPayTime, "yyyyMMddHHmmss", CultureInfo.CurrentCulture, DateTimeStyles.None, out payTime))
            {
                notify.TimeEnd = payTime;
            }
            notify.AccountVersion = GetAccountVersion();
            return notify;
        }

        public int GetAccountVersion()
        {
            int accountVersion;
            if (int.TryParse(MercRetrunPara, out accountVersion))
                return accountVersion;
            return 0;
        }

        public string GetOutTradeNo()
        {
            return MercOrderNo;
        }

        public decimal GetAmount()
        {
            return (decimal)(OrderAmount/100.00);
        }
    }
}
