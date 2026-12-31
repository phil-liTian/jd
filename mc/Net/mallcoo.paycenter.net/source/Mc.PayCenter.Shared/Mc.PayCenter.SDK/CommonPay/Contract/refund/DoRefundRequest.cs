using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CommonPay.refund
{
    public class DoRefundRequest : ChannelBaseRequest
    {
        public ChannelRefundOrder RefundOrder { get; set; }
        public ChannelCommonAccount CommonAccount { get; set; }
    }
}
