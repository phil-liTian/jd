using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Refund
{
    /// <summary>
    /// 查询单个退款单所对应的子单信息
    /// </summary>
    public class QueryRefundOrderResponse
    {
        /// <summary>
        /// 团购Id
        /// </summary>
        public long TuanId { get; set; }

        /// <summary>
        /// 退款现金
        /// </summary>
        public decimal Cash { get; set; }
        /// <summary>
        /// 退回积分
        /// </summary>
        public decimal Score { get; set; }

        /// <summary>
        /// 退款子单数据
        /// </summary>
        public List<RefundOrderItemEntity> RefundOrderItemList { get; set; }
    }

    public class RefundOrderItemEntity
    {
        /// <summary>
        /// 支付子单Id
        /// </summary>
        public string OrderItemId { get; set; }
    }
}
