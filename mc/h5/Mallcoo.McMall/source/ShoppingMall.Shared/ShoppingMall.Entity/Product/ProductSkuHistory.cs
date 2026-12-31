using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 商品sku 上下架操作记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ProductSkuHistory : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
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
        /// 商品名称（冗余）
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// skuID
        /// </summary>
        public string SkuID { get; set; }


        /// <summary>
        /// sku名称（冗余）
        /// </summary>
        public string SkuName { get; set; }

        /// <summary>
        /// 操作类型
        /// </summary>
        public DataOperateType OperateType { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperateTime { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        public bool IsDelete { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录操作人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 记录操作人ID
        /// </summary>
        public long CreatorID { get; set; }

        public ProductSkuHistory()
        {
        }

        public ProductSkuHistory(long mallID, long shopID, long productID, string productName, string skuID, string skuName
            , DataOperateType operateType, string creator, long creatorID)
        {
            MallID = mallID;
            ShopID = shopID;
            ProductID = productID;
            ProductName = productName;
            SkuID = skuID;
            SkuName = skuName;
            OperateType = operateType;
            Creator = creator;
            CreatorID = creatorID;
            CreateTime = DateTime.Now;
            OperateTime = DateTime.Now;
        }
    }
}
