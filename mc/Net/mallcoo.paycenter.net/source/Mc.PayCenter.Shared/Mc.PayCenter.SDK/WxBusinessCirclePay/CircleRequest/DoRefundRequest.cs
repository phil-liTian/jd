using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleRequest
{
    public class DoRefundRequest
    {

        /// <summary>
        /// 
        /// </summary>
        public string sub_mchid { get; set; }

        public string sp_appid { get; set; }

        public string sub_appid { get; set; }

        public string transaction_id { get; set; }

        public string out_trade_no { get; set; }

        public string out_refund_no { get; set; }

        public string reason { get; set; }

        public RefundAmount amount { get; set; }

        public string notify_url { get; set; }
    }

    public class RefundAmount
    {
        public long refund { get; set; }

        public long total { get; set; }

        public string currency { get; set; }
    }
}
