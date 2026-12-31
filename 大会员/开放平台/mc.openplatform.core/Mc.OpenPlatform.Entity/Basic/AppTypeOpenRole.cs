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
    /// 应用类型角色关联表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AppTypeOpenRole : IAutoIncr<long>
    {
        /// <summary>
        /// 接口角色ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 应用类型ID
        /// </summary>
        public long AppTypeID { get; set; }

        /// <summary>
        /// 角色ID
        /// </summary>
        [BsonElement(OpenRole.RoleID)]
        public long OpenRoleID { get; set; }

        /// <summary>
        /// 开发者ID
        /// </summary>
        [BsonElement(DeveloperInfo.DevID)]
        public long DeveloperInfoID { get; set; }
    }
}
