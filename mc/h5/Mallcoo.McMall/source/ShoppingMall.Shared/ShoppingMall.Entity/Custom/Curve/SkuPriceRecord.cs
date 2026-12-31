using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoppingMall.Entity.Custom.Curve
{
    /// <summary>
    /// 商品SKU价格每日记录表
    /// </summary>
    [Table("sku_price_daily")]
    public class SkuPriceDaily : Repository.IEntity.IAutoIncr<long>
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
        /// 日期字符串(年月日)
        /// </summary>
        [Column("date_str")]
        public string DateStr { get; set; }
        /// <summary>
        /// 零售价 商品sku 销售价
        /// </summary>
        [Column("sale_price")]
        public decimal SalePrice { get; set; }

        /// <summary>
        /// 存酒率  该批次截至昨日的累计存酒量/该批次截至昨日累计销售量
        /// </summary>
        [Column("deposit_rate")]
        public decimal DepositRate { get; set; }

        /// <summary>
        /// 指导价 零售价*(1+1.5*(1-存酒率))
        /// </summary>
        [Column("guide_price")]
        public decimal GuidePrice { get; set; }


        /// <summary>
        /// 累计销量
        /// </summary>
        [Column("sale_qty")]
        public int SaleQty { get; set; }

        /// <summary>
        /// 累计存储数量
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

        public SkuPriceDaily()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

        public SkuPriceDaily(long mallID, long shopID, long productID, string skuID, string batch, string dateStr)
        {
            MallID = mallID;
            ShopID = shopID;
            ProductID = productID;
            SkuID = skuID;
            Batch = batch;
            DateStr = dateStr;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            long.TryParse(skuID.Split(',')[0], out long _winebodyId);
            WineBodyID = _winebodyId;
        }
    }
}
