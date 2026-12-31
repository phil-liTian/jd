using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate.JdaResult
{
    /// <summary>
    /// 聚合白条支付退款接口
    /// </summary>
    public class JdaPayDoRefundResult
    {
        /// <summary>
        /// 商户订单号
        /// </summary>
        public string requestNum { get; set; }

        /// <summary>
        ///  商户退款订单号
        /// </summary>
        public string refundRequestNum { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string orderNum { get; set; }

        /// <summary>
        /// 银行退款请求流水号
        /// </summary>
        public string bankRequestNum { get; set; }

        /// <summary>
        /// 退款金额
        /// </summary>
        public string refundAmount { get; set; }
    }
}
