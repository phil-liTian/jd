using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.YOD
{
    /// <summary>
    /// 订单优惠返点记录（目前只有优惠券返点）
    /// </summary>

    [Table("drp_customer_order_rebate")]
    public class DrpOrderRebate : DrpEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [Column("id")]
        public long ID { get; set; }

        /// <summary>
        /// 项目ID
        /// </summary>
        [Column("project_id")]
        public long ProjectID { get; set; }

        /// <summary>
        /// 分销订单ID
        /// </summary>

        [Column("order_id")]
        public long OrderID { get; set; }

        /// <summary>
        /// 分销订单明细ID
        /// </summary>
        [Column("order_item_id")]
        public long OrderItemID { get; set; }

        /// <summary>
        /// '返点类型 1| 优惠券优惠 2|会员折扣优惠 ..(支持其它优惠扩展，比如秒杀、拼团等
        /// </summary>
        [Column("rebate_type")]
        public int RebateType { get; set; }

        /// <summary>
        /// 优惠金额
        /// </summary>
        [Column("amount")]
        public decimal Amount { get; set; }

        /// <summary>
        /// 返点积分
        /// </summary>
        [Column("bonus")]
        public decimal Bonus { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DrpOrderRebate()
        {
            RebateType = 1;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="projectID"></param>
        /// <param name="orderID"></param>
        /// <param name="orderItemID"></param>
        /// <param name="rabateType"></param>
        /// <param name="amount"></param>
        /// <param name="bonus"></param>
        public DrpOrderRebate(long projectID, long orderID, long orderItemID,  decimal amount, decimal bonus)
        {
            ProjectID = projectID;
            OrderID = orderID;
            OrderItemID = orderItemID;
            Amount = amount;
            Bonus = bonus;
            RebateType = 1;
        }
    }
}
