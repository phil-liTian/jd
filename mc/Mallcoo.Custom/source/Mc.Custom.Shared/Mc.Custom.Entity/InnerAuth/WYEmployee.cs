using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.InnerAuth
{
    /// <summary>
    /// 吾悦的员工数据
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WYEmployee : LBaseMPEntity
    {
        /// <summary>
        /// 关联的集团或者商场ID
        /// </summary>
        public long RelatedID { get; set; } = 0;

        /// <summary>
        /// 员工ID
        /// </summary>
        public string EmployeeID { get; set; }
        /// <summary>
        /// 员工名称
        /// </summary>
        public string EmployeeName { get; set; }
        /// <summary>
        /// 工号
        /// </summary>
        public string EmployeeCode { get; set; }
        /// <summary>
        /// 登录名
        /// </summary>
        public string AccountName { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public string Gender { get; set; }
        /// <summary>
        /// 岗位外键
        /// </summary>
        public string PositionID { get; set; }
        /// <summary>
        /// 岗位名称
        /// </summary>
        public string PositionName { get; set; }
        /// <summary>
        /// 关系表中的组织ID 
        /// </summary>
        public string OrgID { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Mc.Mall.Enum.Status Status { get; set; } = Mc.Mall.Enum.Status.Normal;

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public virtual DateTime LastUpdateTime { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
    }
}
