using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    /// <summary>
    /// 系统相关配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SystemConfig : IEntity<string>
    {
        /// <summary>
        /// 自动增长列
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 系统ID
        /// </summary>
        public long SystemID { get; set; }

        /// <summary>
        /// 配置Key
        /// </summary>
        public string ConfigKey { get; set; }

        /// <summary>
        /// 配置Value
        /// </summary>
        public string ConfigValue { get; set; }
    }
}
