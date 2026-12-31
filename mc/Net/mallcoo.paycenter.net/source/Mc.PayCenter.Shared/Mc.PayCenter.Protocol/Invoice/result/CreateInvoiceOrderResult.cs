using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 开票返回结果
    /// </summary>
    public class CreateInvoiceOrderResult
    {
        /// <summary>
        /// 支付中心发票订单Id
        /// </summary>
        public string InvoiceOrderId { get; set; }

        /// <summary>
        /// 发票中心订单号
        /// </summary>
        public string InvoiceOrderNo { get; set; }

        /// <summary>
        /// 跳转地址
        /// </summary>
        public string ReturnUrl { get; set; }
    }
}
