using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Entity
{
    /// <summary>
    /// 开发者权限表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DeveloperAuthority : IAutoIncr<long>
    {
        /// <summary>
        /// 开发者权限ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 权限ID
        /// </summary>
        [BsonElement(Authority.AuthID)]
        public long AuthorityID { get; set; }

        /// <summary>
        /// 开发者ID
        /// </summary>
        [BsonElement(DeveloperInfo.DevID)]
        public long DeveloperInfoID { get; set; }
    }
}
