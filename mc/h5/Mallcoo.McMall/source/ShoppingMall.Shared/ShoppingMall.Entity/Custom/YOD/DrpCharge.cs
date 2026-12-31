using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.YOD
{
    /// <summary>
    /// 钱包记录
    /// </summary>
    [Table("drp_charge")]
   public class DrpCharge : DrpEntity,Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [Column("id")]
        public long ID { get; set; }

        /// <summary>
        /// 分销用户ID
        /// </summary>
        [Column("user_id")]
        public long UID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        [Column("shop_id")]
        public long ShopID { get; set; }


        /// <summary>
        /// 支付中心账号ID 仅分销员
        /// </summary>
        [Column("pay_id")]
        public long PayID { get; set; }

        /// <summary>
        /// 分销单ID
        /// </summary>
        [Column("order_id")]
        public long OrderID { get; set; }

        /// <summary>
        /// 分销单ItemID
        /// </summary>
        [Column("order_item_id")]
        public long OrderItemID { get; set; }

        /// <summary>
        /// drp_sku_order_return 退单表ID
        /// </summary>
        [Column("order_return_id")]
        public long ReturnID { get; set; }


        /// <summary>
        /// 费用类型：1-佣金 | 2-上级佣金 | 3-货款 | 4-平台包装费 | 5-平台抽成 | 6-平台复购抽成 
        /// | 7-平台订货抽成 | 8-押金 | 9 存储服务费| 99-其他
        /// </summary>
        [Column("type")]
        public DrpChargeType Type { get; set; }

        /// <summary>
        /// 金额类型：1-收入 | 2-用户退款 | 3-售后退款
        /// </summary>
        [Column("side")]
        public DrpFinanceType Side { get; set; }

        /// <summary>
        /// 金额比例：佣金比例、平台抽成比例'
        /// </summary>
        [Column("rate")]
        public decimal Rate { get; set; }

        /// <summary>
        /// 金额
        /// </summary>

        [Column("amount")]
        public decimal Amount { get; set; }


        /// <summary>
        /// 
        /// </summary>
        public DrpCharge() {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="shopID"></param>
        /// <param name="payID"></param>
        /// <param name="orderID"></param>
        /// <param name="orderItemID"></param>
        /// <param name="type"></param>
        /// <param name="side"></param>
        /// <param name="rate"></param>
        /// <param name="amount"></param>
        public DrpCharge(long uid, long shopID, long payID, long orderID, long orderItemID, DrpChargeType type, DrpFinanceType side, decimal rate, decimal amount)
        {
            UID = uid;
            ShopID = shopID;
            PayID = payID;
            OrderID = orderID;
            OrderItemID = orderItemID;
            Type = type;
            Side = side;
            Rate = rate;
            Amount = amount;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
