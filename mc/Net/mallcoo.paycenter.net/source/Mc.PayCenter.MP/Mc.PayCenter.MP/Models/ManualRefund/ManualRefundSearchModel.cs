using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.MP.Models.ManualRefund
{
    /// <summary>
    /// 手动退款单查询条件模型 
    /// </summary>
    public class ManualRefundSearchModel
    {
        /// <summary>
        /// 处理状态
        /// </summary>
        public ManualRefundState State { get; set; }
        /// <summary>
        /// 退款单ID
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string  OrderNo { get; set; }
        /// <summary>
        /// 第三方支付单号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public string Channel { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
    }
}