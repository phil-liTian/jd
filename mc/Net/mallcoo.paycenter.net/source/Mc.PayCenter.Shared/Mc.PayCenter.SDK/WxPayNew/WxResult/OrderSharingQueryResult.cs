using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxPayNew.WxResult
{
    /// <summary>
    /// 分账查询任务
    /// </summary>
    public class OrderSharingQueryResult : WxPayNewBaseResult
    {
        public string sub_mchid { get; set; }

        public string transaction_id { get; set; }

        public string out_order_no { get; set; }

        public string order_id { get; set; }

        public string status { get; set; }

        public List<receivers> receivers { get; set; }

        public string close_reason { get; set; }

        public string finish_description { get; set; }

    }

    public class receivers
    {
        public string receiver_mchid { get; set; }

        public string amount { get; set; }

        public string description { get; set; }

        public string result { get; set; }

        public string finish_time { get; set; }

        public string fail_reason { get; set; }

        /// <summary>
        /// 分账接收方类型
        /// </summary>
        public string type { get; set; }
        /// <summary>
        /// 分账接收方账号
        /// </summary>
        public string receiver_account { get; set; }

        /// <summary>
        /// 分账明细单号
        /// </summary>
        public string detail_id { get; set; }


    }
}
