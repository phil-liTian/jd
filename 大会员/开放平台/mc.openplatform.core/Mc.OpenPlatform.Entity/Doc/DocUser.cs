using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.OpenPlatform.Entity.Doc
{
    /// <summary>
    /// 文档平台用户表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DocUser : IAutoIncr<long>
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 用户名（登录名）
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 密码（MD5）
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// 昵称/显示名
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 状态 1:正常 0:禁用
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人名称（管理员）
        /// </summary>
        public string CreateName { get; set; }

        public DocUser()
        {
            State = 1;
            CreateTime = DateTime.Now;
        }
    }
}