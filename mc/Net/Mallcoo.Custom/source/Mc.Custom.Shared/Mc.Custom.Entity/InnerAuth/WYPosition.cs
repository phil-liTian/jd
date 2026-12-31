using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.InnerAuth
{
    /// <summary>
    /// 吾悦岗位信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WYPosition : LBaseMPEntity
    {
        /// <summary>
        /// 关联的集团或者商场ID
        /// </summary>
        public long RelatedID { get; set; } = 0;

        /// <summary>
        /// 岗位ID
        /// </summary>
        public string PositionID { get; set; }
        /// <summary>
        /// 岗位名称
        /// </summary>
        public string PositionName { get; set; }
        /// <summary>
        /// 岗位Code
        /// </summary>
        public string PositionCode { get; set; }
        /// <summary>
        /// 所属组织单元  元数据这个字段存的是basedata
        /// </summary>
        public string OrgID { get; set; }
        /// <summary>
        /// 原岗位信息中的组织ID
        /// </summary>
        public string OldOrgID { get; set; }
        /// <summary>
        /// 上级ID
        /// </summary>
        public string SuperiorHid { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Mc.Mall.Enum.Status Status { get; set; } = Mc.Mall.Enum.Status.Normal;
        /// <summary>
        /// 角色
        /// </summary>
        public List<RoleModel> Roles { get; set; }
        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperaterID { get; set; }
        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperaterTime{ get; set; }
        /// <summary>
        /// 操作人名称
        /// </summary>
        public string Operater { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public virtual DateTime LastUpdateTime { get; set; }
    }
    public class RoleModel {
        /// <summary>
        /// 角色ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 角色名称
        /// </summary>
        public string Name { get; set; }

    }
}
