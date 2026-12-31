using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 商品销量历史（每日凌晨统计前一日，历史）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ProductSaleCountHistory : Repository.IEntity.IEntity<string>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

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
        /// 商品总销量
        /// </summary>
        public int SaleCount { get; set; }

        /// <summary>
        /// 统计时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Time { get;set; }

        /// <summary>
        /// 时间字符串yyyy-MM-dd
        /// </summary>
        public string TimeStr { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public ProductSaleCountHistory()
        {
            CreateTime=DateTime.Now;
            Time=DateTime.Now.AddDays(-1);
            TimeStr = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="productID"></param>
        /// <param name="saleCount"></param>
        /// <param name="time"></param>
        public ProductSaleCountHistory( long mallID,long shopID, long productID, int saleCount,DateTime?time=null)
            :this()
        {
            MallID = mallID;
            ShopID = shopID;
            ProductID = productID;
            SaleCount = saleCount;
            if (time.HasValue) {
                Time=time.Value;
                TimeStr=time.Value.ToString("yyyy-MM-dd");
            }
        }
    }
}
