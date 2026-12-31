using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.DouDian
{
    /// <summary>
    /// 抖音的抖店配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DouDianConfig : BaseEntity, Repository.IEntity.IAutoIncr<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 抖店的店铺ID
        /// </summary>
        public long DouDianShopID { get; set; }
    }
}
