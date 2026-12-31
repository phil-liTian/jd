using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.PPEntity
{
    [BsonIgnoreExtraElements]
    public class Mall_PP : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 集团商场id
        /// </summary>
        public long? GroupID { get; set; }
        /// <summary>
        /// 是否使用自有CRM
        /// </summary>
        public bool GroupMallUseOwnCRM { get; set; }
    }
}
