using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.BatchCustom
{
    /// <summary>
    /// 分销开票 明细
    /// </summary>
    [Table("drp_shop_invoice_item")]
    public class DrpShopInvoiceItem : SqlBaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [Column("id")]
        public long ID { get; set; }

        /// <summary>
        /// 分销开票ID
        /// </summary>
        [Column("drp_shop_invoice_id")]
        public long DrpShopInvoiceID { get; set; }

        /// <summary>
        /// 批量订单ID
        /// </summary>
        [Column("order_id")]
        public long OrderID { get; set; }

        /// <summary>
        ///  批量订单明细ID
        /// </summary>
        [Column("order_detail_id")]
        public long OrderDetailID { get; set; }

        /// <summary>
        /// 库存批次ID
        /// </summary>
        [Column("stock_item_id")]
        public long StockItemID { get; set; }

        /// <summary>
        /// 商品数量
        /// </summary>
        [Column("qty")]
        public int Quantity { get; set; }

        /// <summary>
        /// 开票金额
        /// </summary>
        [Column("amount")]
        public decimal Amount { get; set; }


        /// <summary>
        /// 
        /// </summary>
        public DrpShopInvoiceItem()
        {

        }
    }
}
