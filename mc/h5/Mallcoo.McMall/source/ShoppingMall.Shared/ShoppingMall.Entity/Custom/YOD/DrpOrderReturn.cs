using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.YOD
{
    /// <summary>
    /// 分销退单关联表
    /// </summary>
    [Table("drp_customer_order_return")]
    public class DrpOrderReturn : DrpEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [Column("id")]
        public long ID { get; set; }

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
        /// 电商订单退货明细ID
        /// </summary>
        [Column("ref_return_id")]
        public long RefReturnID { get; set; }

        /// <summary>
        /// 退货数量
        /// </summary>
        [Column("quantity")]
        public int Quantity { get; set; }


        /// <summary>
        /// 积分
        /// </summary>
        [Column("bonus")]
        public decimal Bonus { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DrpOrderReturn()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="orderItemID"></param>
        /// <param name="refReturnID"></param>
        /// <param name="quantity"></param>
        public DrpOrderReturn(long orderID, long orderItemID, long refReturnID, int quantity)
        {
            OrderID = orderID;
            OrderItemID = orderItemID;
            RefReturnID = refReturnID;
            Quantity = quantity;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
