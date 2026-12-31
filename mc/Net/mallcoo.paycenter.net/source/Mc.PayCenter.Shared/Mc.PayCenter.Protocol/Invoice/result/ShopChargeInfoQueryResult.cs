using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 商户开票信息查询(商圈收付通)
    /// </summary>
    public class ShopChargeInfoQueryResult
    {
        /// <summary>
        /// 是否启用手续费开票
        /// </summary>
        public bool InvoiceEnabled { get; set; }
        /// <summary>
        /// 待开票金额
        /// </summary>
        public long WatiInvoicedAmount { get; set; }
        /// <summary>
        /// 已开票金额
        /// </summary>
        public long InvoicedAmount { get; set; }
        /// <summary>
        /// 未解锁金额
        /// </summary>
        public long LockedAmount { get; set; }

        /// <summary>
        /// 退款期限（天）
        /// </summary>
        public int RefundPeriod { get; set; }

        /// <summary>
        /// 手续费详情列表
        /// </summary>
        public List<ChargeInvoiceDetail> ChargeList { get; set; }
    }


    /// <summary>
    /// 手续费详情
    /// </summary>
    public class ChargeInvoiceDetail
    {
        /// <summary>
        /// 支付时间
        /// </summary>
        public string PayTime { get; set; }
        /// <summary>
        /// 业务名称
        /// </summary>
        public string AppName { get; set; }
        /// <summary>
        /// 业务名称
        /// </summary>
        public int AppId { get; set; }
        /// <summary>
        ///支付中心订单号
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 开票状态
        /// </summary>
        public QueryInvoiceStatus Status { get; set; }

        /// <summary>
        /// 开票状态描述
        /// </summary>
        public string StatusDesc { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public decimal Amount { get; set; }
    }
}
