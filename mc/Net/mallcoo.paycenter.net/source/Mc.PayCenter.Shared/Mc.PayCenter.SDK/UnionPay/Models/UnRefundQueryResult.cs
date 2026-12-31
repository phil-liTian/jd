using System;
using System.Globalization;
using Mc.PayCenter.SDK.McNotify;

namespace Mc.PayCenter.SDK.UnionPay.Models
{
    public class UnRefundQueryResult:UnPayQueryResult,IRefundNotify
    {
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
