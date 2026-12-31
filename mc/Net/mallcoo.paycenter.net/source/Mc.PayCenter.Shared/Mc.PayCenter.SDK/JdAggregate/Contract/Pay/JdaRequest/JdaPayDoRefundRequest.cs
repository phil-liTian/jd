using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate.JdaRequest
{
    /// <summary>
    /// 退款接口
    /// </summary>
    public class JdaPayDoRefundRequest : JdaBaseRequest
    {
        /// <summary>
        ///  店铺编号
        /// </summary>
        public string shopNum { get; set; }

        /// <summary>
        /// 商户订单号
        /// </summary>
        public string requestNum { get; set; }

        /// <summary>
        /// 商户退款订单号
        /// </summary>
        public string refundRequestNum { get; set; }

        /// <summary>
        /// 分账退款list
        /// </summary>
        public List<LedgerInfo> ledgerInfoList { get; set; }

        /// <summary>
        /// 部分退款金额
        /// </summary>
        public string refundPartAmount { get; set; }
    }

    /// <summary>
    /// 分账退款list
    /// </summary>
    public class LedgerInfo
    {
        /// <summary>
        /// 退款金额
        /// </summary>
        public string amount { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>
        public string customerNum { get; set; }
    }
}
