using Mc.Tuan.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Tuan.API.ContractModel.Coupon;

namespace Mc.Tuan.API.ContractModel.Dto
{
    /// <summary>
    /// 订单详情传输对象
    /// </summary>
    public class OrderItemDto
    {
        /// <summary>
        /// 订单详情号
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// 支付单号
        /// </summary>
        public string OrderId { get; set; }
        /// <summary>
        /// 订单状态
        /// </summary>
        public OrderStatus OrderStatus { get; set; }
        /// <summary>
        /// 退款状态
        /// </summary>
        public OrderRefundStatus RefundStatus { get; set; }
        /// <summary>
        /// 可退款
        /// </summary>
        public bool CanRefund { get; set; }
        /// <summary>
        /// 过期是否自动退款
        /// </summary>
        public bool ExpireAutoRefund { get; set; }
        /// <summary>
        /// 退款可得
        /// </summary>
        /// <remarks>
        /// 可退款，但退款不可得的时候，申请退款按钮显示灰色
        /// 退款不可得有以下可能
        /// 1. 购买卡券已被核销
        /// 2. 支付单超过退款最大时间
        /// </remarks>
        public bool RefundAvailable { get; set; }
        /// <summary>
        /// 退款不可得原因
        /// </summary>
        public string InAvailableReason { get; set; }
        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundOrderId { get; set; }
        public List<CouponDetail> Coupons { get; set; } 

        public int SequenceCode { get; set; }

        public string SequenceCodeText { get; set; }

        /// <summary>
        /// 是否是退款
        /// </summary>
        public bool IsRefund { get; set; }

        public bool IsCalculate { get; set; }

        /// <summary>
        /// 已退积分
        /// </summary>
        public decimal SequenceCodeScore { get; set; }
        /// <summary>
        /// 积分退还状态
        /// </summary>
        public OrderResourceStatus ScoreReturnStatus { get; set; }

        /// <summary>
        /// 已退金额
        /// </summary>
        public decimal SequenceRefundedCash { get; set; }
    }
}
