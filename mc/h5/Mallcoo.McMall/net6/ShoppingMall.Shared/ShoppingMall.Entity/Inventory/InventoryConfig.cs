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
    /// 库存配置
    /// </summary>
    [BsonIgnoreExtraElements]
    [Obsolete]
    public class InventoryConfig : Repository.IEntity.IEntity<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID{ get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID{ get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID{ get; set; }

        /// <summary>
        /// 第三方接口类型
        /// </summary>
        public InventoryThirdType ThirdType { get; set; }

        public InventoryConfig()
        {
            ThirdType = InventoryThirdType.Mall;
        }
    }
}
