using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleRequest
{
    public class RefundQueryRequest
    {
        public string refund_id { get; set; }

        public string sub_mchid { get; set; }
    }
}
