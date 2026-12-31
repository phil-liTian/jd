using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 商品同步配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ProductSyncConfig : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 同步类型
        /// </summary>
        public ProductSource3TP SyncType { get; set; }

        /// <summary>
        /// 同步商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 同步商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 商场分账账号
        /// </summary>
        public long? MallShareAccount { get; set; }

    }
}
