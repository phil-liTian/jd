using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Request
{
    /// <summary>
    /// 开票中心 状态通知
    /// </summary>
    public class InvoiceStatusChangeRequest: BaseRequest
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 发票订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 发票中心订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 开票业务单号
        /// </summary>
        public string BusinessOrderNo { get; set; }

        /// <summary>
        /// 开票状态 1：预下单成功，-1：预下单超时，-4：申请失败，
        /// 2：开票中，-2：开票超时，3：开票成功，-3:开票失败
        /// </summary>
        public int InvoiceStatus { get; set; }


        /// <summary>
        /// 操作时间
        /// </summary>
        public string OpTime { get; set; }
    }
}
