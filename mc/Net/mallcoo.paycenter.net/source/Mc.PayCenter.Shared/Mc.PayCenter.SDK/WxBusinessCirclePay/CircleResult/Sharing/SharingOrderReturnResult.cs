using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleResult
{
    public class SharingOrderReturnResult : WxBusinessCirclePayBaseResult
    {
        /// <summary>
        /// 
        /// </summary>
        public string sub_mchid { get; set; }

        public string order_id { get; set; }

        public string out_order_no { get; set; }

        public string out_return_no { get; set; }

        public string return_mchid { get; set; }

        public long amount { get; set; }

        public string return_no { get; set; }

        public string result { get; set; }

        public string fail_reason { get; set; }

        public string finish_time { get; set; }
    }
}
