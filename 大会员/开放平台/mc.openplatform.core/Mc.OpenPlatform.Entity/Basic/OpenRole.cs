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
    /// 开放平台角色
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OpenRole : IAutoIncr<long>
    {
        #region 常量

        /// <summary>
        /// 角色ID
        /// </summary>
        public const string RoleID = "RoleID";

        #endregion

        /// <summary>
        /// 接口角色ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 角色名称
        /// </summary>
        public string RoleName { get; set; }

        /// <summary>
        /// 角色描述
        /// </summary>
        public string RoleDesc { get; set; }

        /// <summary>
        /// 权限点集合
        /// </summary>
       // public List<long> AuthorityIDList { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        /// 创建人名称
        /// </summary>
        public string CreateName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后一次修改人ID
        /// </summary>
        public long LastUpdatorID { get; set; }

        /// <summary>
        /// 最后一次修改人
        /// </summary>
        public string LastUpdator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LastUpdateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Mc.Mall.Enum.Status State { get; set; }

        /// <summary>
        /// 排序字段、权重
        /// </summary>
        public int Rank { get; set; }

        public OpenRole()
        {
            State = Mall.Enum.Status.Normal;
            Rank = 0;
        }
    }
}
