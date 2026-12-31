using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CommonPay.pay
{
    public class PayCallbackRequest : ChannelBaseRequest
    {
        public string OrderId { get; set; }
        public Dictionary<string, string> HeaderList { get; set; }
        public string RequestBody { get; set; }
        public ChannelCommonAccount CommonAccount { get; set; }
    }
}
