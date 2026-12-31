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
    /// 角色权限对应关系
    /// </summary>
    public class OpenRoleAuthority : IAutoIncr<long>
    {
        /// <summary>
        /// 角色权限对应关系ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 角色ID
        /// </summary>
        [BsonElement(OpenRole.RoleID)]
        public long RoleID { get; set; }

        /// <summary>
        /// 权限ID
        /// </summary>
        [BsonElement(Authority.AuthID)]
        public long AuthorityID { get; set; }

    }
}
