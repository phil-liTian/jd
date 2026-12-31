using Mc.MPUserIdentity.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.MPUserIdentity.Entity
{
    /// <summary>
    /// 用户认证配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class AuthConfig : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 集团类型
        /// </summary>
        public string GroupName { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 配置类型   1 集团   2 商场   3商户
        /// </summary>
        public AuthOrgType AuthOrgType { get; set; }
        /// <summary>
        /// 是否指定用户
        /// </summary>
        public int? HasAppointUser { get; set; }
        /// <summary>
        /// 指定的用户账号列表
        /// </summary>
        public string AppointUserName { get; set; }
        /// <summary>
        /// 是否开启二次验证
        /// </summary>
        public bool IsAuth { get; set; }
        /// <summary>
        /// 认证类型
        /// </summary>
        public AuthType AuthType { get; set; }
        /// <summary>
        /// 是否开启闲置登出
        /// </summary>
        public bool IsAutoLogOut { get; set; }
        /// <summary>
        /// 闲置登出时间（单位分钟）
        /// </summary>
        public int? AutoLogOutMinute { get; set; }
        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 是否开启强制修改密码
        /// </summary>
        public bool IsForceModifyPassword { get; set; }

        /// <summary>
        /// 修改密码有效天数【大于0】
        /// </summary>
        public int? ModifyValidDays { get; set; }

        #region 通用字段
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Createtime { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }
        #endregion
    }
}