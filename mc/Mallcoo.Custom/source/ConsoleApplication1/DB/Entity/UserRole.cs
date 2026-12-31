using Mc.Custom.Entity;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole.DB.Entity
{
    /// <summary>
    /// 联登用户角色
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserRole : LBaseMPEntity
    {
        /// <summary>
        /// 项目ID
        /// </summary>
        public long ProjectConfigID { get; set; } = 3;

        /// <summary>
        /// 关联ID
        /// </summary>
        public string ThirdRoleID { get; set; }

        /// <summary>
        /// 第三方角色名称
        /// </summary>
        public string ThirdRoleName { get; set; }

        /// <summary>
        /// 角色ID
        /// </summary>
        public List<long> McRoleIDList { get; set; }

        /// <summary>
        /// 角色名称
        /// </summary>
        public string McRoleName { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }
    }

}
