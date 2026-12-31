using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleRequest
{
    public class FinishSharingOrderRequest
    {
        public string sub_mchid { get; set; }

        public string transaction_id { get; set; }

        public string out_order_no { get; set; }

        public string description { get; set; }
    }
}
