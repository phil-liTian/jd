using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.YOD
{
    /// <summary>
    /// 电商订单支付用户信息（仅分销使用）
    /// </summary>
    [Table("drp_shop_pay")]
    public class DrpShopPay : Repository.IEntity.IAutoIncr<long>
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
        /// 交易ID
        /// </summary>
        [Column("trade_id")]
        public long TradeID { get; set; }

        /// <summary>
        /// 电商订单ID
        /// </summary>
        [Column("order_id")]
        public long OrderID { get; set; }

        /// <summary>
        /// 下单用户ID
        /// </summary>
        [Column("customer_id")]
        public long CustomID { get; set; }

        /// <summary>
        /// 微信OpenID
        /// </summary>
        [Column("open_id")]
        public string OpenID { get; set; }

        /// <summary>
        /// 是否删除，0.未删除，1.已删除
        /// </summary>
        [Column("is_delete")]
        public bool IsDelete { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Column("create_time")]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DrpShopPay()
        {
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="projectID"></param>
        /// <param name="tradeID"></param>
        /// <param name="orderID"></param>
        /// <param name="customID"></param>
        /// <param name="openID"></param>
        public DrpShopPay(long projectID, long tradeID, long orderID, long customID, string openID)
        {
            ProjectID = projectID;
            TradeID = tradeID;
            OrderID = orderID;
            CustomID = customID;
            OpenID = openID;
            CreateTime = DateTime.Now;
        }
    }
}
