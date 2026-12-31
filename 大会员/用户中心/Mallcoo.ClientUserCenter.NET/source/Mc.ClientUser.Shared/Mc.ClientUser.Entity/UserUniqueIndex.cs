using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    [BsonIgnoreExtraElements]
    public class UserUniqueIndex : IEntity<string>
    {
        /// <summary>
        /// 签到唯一索引
        /// </summary>
        [BsonId]
        public string ID { get; set; }
       
        public bool IsLock { get; set; }
        public long UserID { get; set; }
    }
}
