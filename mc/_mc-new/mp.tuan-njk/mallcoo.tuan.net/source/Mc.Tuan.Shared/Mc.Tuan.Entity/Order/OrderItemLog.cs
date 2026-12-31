using Mc.Tuan.Enum;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity
{
    /// <summary>
    /// 订单日志
    /// </summary>
    public class OrderItemLog : IEntity<string>
    {
        public OrderItemLog() { }

        public OrderItemLog(Order order)
        {
            OrderId = order.ID;
            Version = order.Version + 1;
            GenerateId();
            Time = DateTime.Now;
        }

        public OrderItemLog(OrderItem orderItem)
        {
            OrderId = orderItem.OrderId;
            OrderItemId = orderItem.ID;
            Version = orderItem.Version + 1;
            GenerateId();
            Time = DateTime.Now;
            OldInternalStatus = 0;
            NewInternalStatus = 0;
        }
        public string ID { get; set; }
        /// <summary>
        /// 时间
        /// </summary>
        public DateTime Time { get; set; }
        /// <summary>
        /// 订单Id
        /// </summary>
        public string OrderId { get; set; }
        /// <summary>
        /// 订单详情Id
        /// </summary>
        public string OrderItemId { get; set; }
        /// <summary>
        /// 修改前状态
        /// </summary>
        public OrderStatus OldOrderStatus { get; set; }
        /// <summary>
        /// 修改后状态
        /// </summary>
        public OrderStatus NewOrderStatus { get; set; }
        /// <summary>
        /// 修改前资金支付状态
        /// </summary>
        public MoneyPayStatus OldCashPayStatus { get; set; }
        /// <summary>
        /// 修改后资金支付状态
        /// </summary>
        public MoneyPayStatus NewCashPayStatus { get; set; }
        /// <summary>
        /// 修改前退款状态
        /// </summary>
        public OrderRefundStatus OldRefundStatus { get; set; }
        /// <summary>
        /// 修改后退款状态
        /// </summary>
        public OrderRefundStatus NewRefundStatus { get; set; }
        /// <summary>
        /// 修改前资金退款状态
        /// </summary>
        public MoneyRefundStatus OldCashRefundStatus { get; set; }
        /// <summary>
        /// 修改后资金退款状态
        /// </summary>
        public MoneyRefundStatus NewCashRefundStatus { get; set; }
        /// <summary>
        /// 修改前卡券状态
        /// </summary>
        public CouponStatus OldCouponStatus { get; set; }
        /// <summary>
        /// 修改后卡券状态
        /// </summary>
        public CouponStatus NewCouponStatus { get; set; }
        /// <summary>
        /// 修改前退款单号
        /// </summary>
        public string OldRefundOrderId { get; set; }
        /// <summary>
        /// 修改后退款单号
        /// </summary>
        public string NewRefundOrderId { get; set; }
        /// <summary>
        /// 修改前第三方支付单号
        /// </summary>
        public string OldPayNumber { get; set; }
        /// <summary>
        /// 修改后第三方支付单号
        /// </summary>
        public string NewPayNumber { get; set; }
        /// <summary>
        /// 版本号
        /// </summary>
        public int Version { get; set; }
        /// <summary>
        /// 其他内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 修改前拼单状态
        /// </summary>
        public GroupStatus OldGroupStatus { get; set; }
        /// <summary>
        /// 修改后拼单状态
        /// </summary>
        public GroupStatus NewGroupStatus { get; set; }
        /// <summary>
        /// 修改前积分抵扣状态
        /// </summary>
        public OrderResourceStatus OldScoreStatus { get; set; }
        /// <summary>
        /// 修改后积分抵扣状态
        /// </summary>
        public OrderResourceStatus NewScoreStatus { get; set; }
        // 数据库中存在，实体不存在
        public int? OldInternalStatus { get; set; } = 0;
        public int? NewInternalStatus { get; set; } = 0;

        public void GenerateId()
        {
            if (!string.IsNullOrEmpty(ID))
                return;
            if (Version == 0)
                throw new ArgumentNullException("Version");
            if (!string.IsNullOrEmpty(OrderItemId))
            {
                ID = string.Format("{0}_{1}", OrderItemId, Version);
            }
            else if (!string.IsNullOrEmpty(OrderId))
            {
                ID = string.Format("{0}_{1}", OrderId, Version);
            }
            else
                throw new ArgumentNullException("OrderId,OrderItemId");
        }
    }
}
