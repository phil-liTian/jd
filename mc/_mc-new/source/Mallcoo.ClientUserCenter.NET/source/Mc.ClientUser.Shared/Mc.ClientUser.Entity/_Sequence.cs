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
    ///自增表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class _Sequence: IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 自增数
        /// </summary>
        public long IncID { get; set; }
    }
}
