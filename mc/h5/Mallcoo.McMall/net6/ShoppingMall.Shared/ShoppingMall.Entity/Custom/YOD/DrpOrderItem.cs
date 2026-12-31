using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.YOD
{
    /// <summary>
    /// 分销单明细
    /// </summary>
    [Table("drp_customer_order_item")]
   public  class DrpOrderItem :DrpEntity, Repository.IEntity.IAutoIncr<long>

    {
        /// <summary>
        ///id
        /// </summary>
        [Column("id")]
        public long ID { get; set; }

        /// <summary>
        /// 项目ID
        /// </summary>
        [Column("project_id")]
        public long MallID { get; set; }

        /// <summary>
        ///分销商品规格ID
        /// </summary>
        [Column("sku_id")]
        public long SkuID { get; set; }

        /// <summary>
        ///商品商户ID
        /// </summary>
        [Column("shop_id")]
        public long ShopID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        [Column("order_id")]
        public long OrderID { get; set; }

        /// <summary>
        ///电商订单ID
        /// </summary>
        [Column("ref_order_id")]
        public long RefOrderID { get; set; }

        /// <summary>
        ///电商订单详情ID
        /// </summary>
        [Column("ref_item_id")]
        public long RefOrderItemID { get; set; }

        /// <summary>
        ///库存批次ID
        /// </summary>
        [Column("stock_item_id")]
        public long StockItemID { get; set; }

     

        /// <summary>
        ///下单数量
        /// </summary>
        [Column("quantity")]
        public int Quantity { get; set; }

        /// <summary>
        ///退单数量
        /// </summary>
        [Column("return_qty")]
        public int ReturnQuantity { get; set; }

        /// <summary>
        /// 退单金额
        /// </summary>
        [Column("return_amt")]
        public decimal ReturnAmount { get; set; }

        /// <summary>
        ///单价
        /// </summary>
        [Column("price")]
        public decimal Price { get; set; }


        /// <summary>
        ///订单金额
        /// </summary>
        [Column("amount")]
        public decimal Amount { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        [Column("bonus")]
        public decimal Bonus { get; set; }

        /// <summary>
        /// 退积分
        /// </summary>
        [Column("return_bonus")]
        public decimal ReturnBonus { get; set; }

        /// <summary>
        /// 补货状态
        /// </summary>
        [Column("rs_status")]
        public int RsStatus { get; set; }
        /// <summary>
        /// 补货状态 4 补货成功
        /// </summary>
        [Column("rs_Quantity")]
        public int RsQuantity { get; set; }



        /// <summary>
        /// 
        /// </summary>
        public DrpOrderItem() {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="skuID"></param>
        /// <param name="shopID"></param>
        /// <param name="orderID"></param>
        /// <param name="refOrderID"></param>
        /// <param name="refOrderItemID"></param>
        /// <param name="stockItemID"></param>
        public DrpOrderItem(long mallID, long skuID, long shopID, long orderID, long refOrderID, long refOrderItemID, long stockItemID)
        {
            MallID = mallID;
            SkuID = skuID;
            ShopID = shopID;
            OrderID = orderID;
            RefOrderID = refOrderID;
            RefOrderItemID = refOrderItemID;
            StockItemID = stockItemID;

            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
