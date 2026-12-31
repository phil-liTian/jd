using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate.JdaRequest
{
    /// <summary>
    /// 订单查询状态
    /// </summary>
    public class JdaPayOrderQueryRequest : JdaBaseRequest
    {
        /// <summary>
        /// 店铺编号
        /// </summary>
        public string shopNum { get; set; }

        /// <summary>
        /// 商户订单号
        /// </summary>
        public string requestNum { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string orderNum { get; set; }

        /// <summary>
        /// 商户退款订单号
        /// </summary>
        public string refundRequestNum { get; set; }

        /// <summary>
        /// 分账订单号
        /// </summary>
        public string ledgerRequestNum { get; set; }

    }
}
