using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.ERP
{
    /// <summary>
    ///  商品码生成批次信息
    /// </summary>
    [Table("product_batch")]
    public class CustomProductBatch : Repository.IEntity.IAutoIncr<long>
    {

        /// <summary>
        /// 主键Id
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
        /// skuid
        /// </summary>
        [Column("sku_id")]
        public string SkuID { get; set; }

        /// <summary>
        /// 酒体id
        /// </summary>
        [Column("winebody_id")]
        public long WineBodyID { get; set; }

        /// <summary>
        /// 批次生成总数量
        /// </summary>
        [Column("total")]
        public long Total { get; set; }


        /// <summary>
        /// 批次
        /// </summary>
        [Column("batch")]
        public string Batch { get; set; }

        /// <summary>
        /// 是否售完，按照凌晨统计为准，若销售完，后续添加批次库存，则依然为销售完（指导价统计）
        /// </summary>
        [Column("sale_over")]
        public bool SaleOver { get; set; }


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
        /// 更新时间
        /// </summary>
        [Column("update_time")]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CustomProductBatch()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

        public CustomProductBatch(long mallID, long shopID, long productID, string skuID, long total, string batch)
        {
            MallID = mallID;
            ShopID = shopID;
            ProductID = productID;
            SkuID = skuID;
            Total = total;
            Batch = batch;
            long.TryParse(SkuID.Split(',')[0], out long _wineBodyId);
            WineBodyID = _wineBodyId;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
