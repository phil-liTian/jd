using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.Curve
{

    /// <summary>
    /// 商品销量累计
    /// </summary>

    [Table("product_sale_total")]
    public class ProductSaleTotal : Repository.IEntity.IAutoIncr<long>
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
        /// 商户ID
        /// </summary>
        [Column("shop_id")]
        public long ShopID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        [Column("product_id")]
        public long ProductID { get; set; }

        /// <summary>
        /// sku id
        /// </summary>
        [Column("sku_id")]
        public string SkuID { get; set; }

        /// <summary>
        /// 酒体ID
        /// </summary>
        [Column("winebody_id")]
        public long WineBodyID { get; set; }

        /// <summary>
        /// 批次号 
        /// </summary>
        [Column("batch")]
        public string Batch { get; set; }

        /// <summary>
        /// 销量
        /// </summary>
        [Column("sale_qty")]
        public int SaleQty { get; set; }

        /// <summary>
        /// 存储数量
        /// </summary>
        [Column("deposit_qty")]
        public int DepositQty { get; set; }

        /// <summary>
        /// 是否删除 是否删除 0 未删除 1 删除
        /// </summary>
        [Column("is_delete")]
        public bool IsDelete { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Column("create_time")]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        [Column("update_time")]
        public DateTime UpdateTime { get; set; }

        public ProductSaleTotal()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

        public ProductSaleTotal(long mallID, long shopID, long productID, string skuID, string batch)
        {
            MallID = mallID;
            ShopID = shopID;
            ProductID = productID;
            SkuID = skuID;
            Batch = batch;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            long.TryParse(skuID.Split(',')[0], out long _wineBodyId);
            WineBodyID = _wineBodyId;
        }
    }
}
