using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.MP.Models.ManualRefund
{
    /// <summary>
    /// 手动退款单处理模型
    /// </summary>
    public class ManualRefundProcessModel
    {
        /// <summary>
        /// 需要处理的ID列表字符串，以逗号分隔
        /// </summary>
        public string Ids { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 是否处理或取消
        /// </summary>
        public bool IsProcessed { get; set; }
        /// <summary>
        /// 退款时间
        /// </summary>
        public DateTime ProcessTime { get; set; }
        /// <summary>
        /// 第三方退款单号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 手动退款渠道
        /// </summary>
        public string RefundChannel { get; set; }
        /// <summary>
        /// 退款账号
        /// </summary>
        public string RefundSellerId { get; set; }
        /// <summary>
        /// 收款账号，买家账号
        /// </summary>
        public string ReciveAccount { get; set; }
    }
}