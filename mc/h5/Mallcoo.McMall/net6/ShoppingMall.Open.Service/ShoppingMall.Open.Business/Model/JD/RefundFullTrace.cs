using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.Model.JD
{
    public class RefundFullTraceRequest
    {
        /// <summary>
        /// 京东订单ID
        /// </summary>
        public string orderNo { get; set; }

        /// <summary>
        /// 退款类型 1:售后退款
        /// </summary>
        public int refundType { get; set; }

        /// <summary>
        /// 退款服务单号
        /// </summary>
        public string serviceId { get; set; }

        public string id { get; set; }

        public string time { get; set; }

        /// <summary>
        /// 消息类型：109：退款
        /// </summary>
        public int type { get; set; }
    }
}
