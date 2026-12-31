using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request
{
    /// <summary>
    /// 查询退款
    /// refund_id , out_refund_no , order_id 三选一，
    /// </summary>
    public class QueryRefundRequest
    {
        /// <summary>
        /// 抖音开平内部交易退款单号，长度 <=  64byte
        /// </summary>
        public string order_id { get; set; }

        /// <summary>
        /// 开发者系统生成的退款单号，长度 <=  64byte
        /// </summary>
        public string out_refund_no { get; set; }

        /// <summary>
        /// 抖音开平内部交易订单号，    长度 <=  64byte
        /// </summary>
        public string refund_id { get; set; }
    }
}
