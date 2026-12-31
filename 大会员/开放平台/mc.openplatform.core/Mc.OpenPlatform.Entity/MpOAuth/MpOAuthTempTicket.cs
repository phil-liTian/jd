using Mc.OpenPlatform.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.OpenPlatform.Entity
{
    /// <summary>
    /// 临时票据表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MpOAuthTempTicket : IEntity<string>
    {
        /// <summary>
        /// 临时票据ID
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 临时票券
        /// </summary>
        public string Ticket { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 集团ID（项目ID）SP_Mall.ProjectConfig.ID
        /// </summary>
        public long ProjectID { get; set; }

        /// <summary>
        /// 用户类型
        /// </summary>
        public UserType Type { get; set; }

        /// <summary>
        /// 开发者ID
        /// </summary>
        [BsonElement(DeveloperInfo.DevID)]
        public long DeveloperInfoID { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public MpOAuthTempTicket()
        {
            CreateTime = DateTime.Now;
            UpdateTime = CreateTime;
        }
    }
}
