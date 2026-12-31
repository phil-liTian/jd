using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleResult
{
    public class DoRefundResult : WxBusinessCirclePayBaseResult
    {
        public string refund_id { get; set; }

        public string out_refund_no { get; set; }

        public string create_time { get; set; }

        public RefundResultAmount amount { get; set; }

        public List<promotion_detail> promotion_detail { get; set; }

    }

    public class RefundResultAmount
    {
        public long refund { get; set; }

        public long payer_refund { get; set; }

        public long discount_refund { get; set; }

        public string currency { get; set; }

    }

    public class promotion_detail
    {
        public string promotion_id { get; set; }

        public string scope { get; set; }

        public string type { get; set; }

        public long amount { get; set; }

        public long refund_amount { get; set; }

    }

}
