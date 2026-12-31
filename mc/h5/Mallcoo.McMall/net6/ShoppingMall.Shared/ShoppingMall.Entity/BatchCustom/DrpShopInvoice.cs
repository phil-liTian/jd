using ShoppingMall.Enum.BatchCustom;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoppingMall.Entity.BatchCustom
{
    /// <summary>
    /// 分销开票
    /// </summary>
    [Table("drp_shop_invoice")]
    public class DrpShopInvoice : SqlBaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [Column("id")]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        [Column("mall_id")]
        public long MallID { get; set; }

        /// <summary>
        /// 批量订单ID
        /// </summary>
        [Column("order_id")]
        public long OrderID { get; set; }

        /// <summary>
        /// 经销商ID
        /// </summary>
        [Column("agent_id")]
        public long AgentID { get; set; }

        /// <summary>
        /// 下单人ID
        /// </summary>
        [Column("user_id")]
        public long UserID { get; set; }

        /// <summary>
        /// 开票来源 1 批量下单
        /// </summary>
        [Column("source_type")]
        public DrpInvoiceType SourceType { get; set; }

        /// <summary>
        /// 开票商户ID
        /// </summary>
        [Column("shop_id")]
        public long ShopID { get; set; }

        /// <summary>
        /// 开票状态 0 无需开票 1 待开票 2 已开票
        /// </summary>
        [Column("invoice_status")]
        public DrpInvoiceStatusEnum InvoiceStatus { get; set; }

        /// <summary>
        /// 开票时间
        /// </summary>
        [Column("invoice_time")]
        public DateTime? InvoiceTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DrpShopInvoice()
        {

        }
    }
}
