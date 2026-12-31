using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{

    /// <summary>
    /// 订单营销活动类型
    /// </summary>
    [Table("order_promotion_type")]
    public class OrderPromotionType : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [Column("id")]
        public long ID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        [Column("order_id")]
        public long OrderID { get; set; }

        /// <summary>
        /// 营销活动类型
        /// </summary>
        [Column("promotion_type")]
        public PromotionCatetory PromotionType { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Column("create_time")]
        public DateTime CreateTime { get; set; }


    }
}
