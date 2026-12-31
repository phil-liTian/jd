using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.CheckIn
{
    [BsonIgnoreExtraElements]
    public class CheckinUniqueIndex : IEntity<string>
    {
        /// <summary>
        /// 签到唯一索引
        /// </summary>
        [BsonId]
        public string ID { get; set; }
    }
}
