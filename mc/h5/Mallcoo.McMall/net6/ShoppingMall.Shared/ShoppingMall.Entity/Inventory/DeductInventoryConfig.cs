using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 扣除库存配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DeductInventoryConfig : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 第三方接口类型
        /// </summary>
        public InventoryThirdType Type { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public DeductInventoryConfig()
        {
            Type = InventoryThirdType.Mall;
        }
    }
}
