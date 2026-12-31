using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.Curve
{
    /// <summary>
    /// 每日商品价格统计任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SkuPriceRecordTask: Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// sku id
        /// </summary>
        public string SkuID { get; set; }

        /// <summary>
        /// 批次号 
        /// </summary>
        public string Batch { get; set; }

        /// <summary>
        /// 唯一主键 Batch_SkuID
        /// </summary>
        public string UniqueID { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public long ExecuteCount { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        public DateTime ExecuteTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public SkuPriceRecordTask() {
            CreateTime = DateTime.Now;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="productID"></param>
        /// <param name="skuID"></param>
        /// <param name="batch"></param>
        public SkuPriceRecordTask(long mallID, long shopID, long productID, string skuID, string batch)
        {
            MallID = mallID;
            ShopID = shopID;
            ProductID = productID;
            SkuID = skuID;
            Batch = batch;
            ExecuteTime = DateTime.Now;
            CreateTime = DateTime.Now;
        }
    }
}
