using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CommonPay.pay
{
    public class PayOrderQueryRequest : ChannelBaseRequest
    {
        public ChannelPaymentOrder PaymentOrder { get; set; }
        public ChannelCommonAccount CommonAccount { get; set; }
    }
}
