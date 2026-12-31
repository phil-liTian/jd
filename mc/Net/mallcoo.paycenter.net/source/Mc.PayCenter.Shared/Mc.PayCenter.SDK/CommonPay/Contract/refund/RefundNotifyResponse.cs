using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CommonPay.refund
{
    public class RefundNotifyResponse
    {
        public string RefundTransactionId { get; set; }
        public int RefundState { get; set; }
        /**
         * 可以为null,只有退款成功的时候才会有值
         */
        public DateTime? RefundTime { get; set; }
        public string Buyer { get; set; }
        public string ErrCode { get; set; }
        public string ErrMsg { get; set; }
    }
}
