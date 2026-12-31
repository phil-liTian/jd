using Mc.MPUserIdentity.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.MPUserIdentity.Entity
{
    /// <summary>
    /// 后台用户登录日志
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class LoginLog : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 登录名
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 昵称，显示名称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 真实姓名
        /// </summary>
        public string RealName { get; set; }
        /// <summary>
        ///手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// E-mail
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 身份类别，1：内部用户，2：商场用户，3：商户用户，4：集团商场用户，5：连锁商户用户
        /// </summary>
        public CMSUserType IdentityType { get; set; }
        /// <summary>
        /// 角色列表
        /// </summary>
        public List<long> RoleIDList { get; set; }
        /// <summary>
        /// 关联角色名
        /// </summary>
        public string RoleName { get; set; }
        /// <summary>
        ///关联商场ID
        /// </summary>
        public List<long> MallIDList { get; set; }
        /// <summary>
        /// 关联商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        ///登录时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? LoginTime { get; set; }
        /// <summary>
        ///登录IP
        /// </summary>
        public string LoginIP { get; set; }
        /// <summary>
        /// 用户登录系统版本（1：CMS定制版；2：MP标准版）
        /// </summary>
        public int SiteType { get; set; }
        /// <summary>
        /// 日志类型   0登录  1登出
        /// </summary>
        public int LogType { get; set; }
    }
}
