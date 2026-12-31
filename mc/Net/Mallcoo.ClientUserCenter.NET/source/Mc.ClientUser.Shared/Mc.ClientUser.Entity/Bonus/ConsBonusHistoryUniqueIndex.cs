using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 消费记录唯一索引
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ConsBonusHistoryUniqueIndex : IEntity<string>
    {
        /// <summary>
        /// 签到唯一索引
        /// </summary>
        [BsonId]
        public string ID { get; set; }
    }
}
