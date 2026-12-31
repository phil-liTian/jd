using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.OpenPlatform.Entity
{
    /// <summary>
    /// 临时票据表
    /// </summary>
    public class OAuthTempTicket : IEntity<string>
    {
        public const string WAID = "WAID";

        /// <summary>
        /// 临时票据ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 临时票券
        /// </summary>
        public string Ticket { get; set; }

        /// <summary>
        /// 站点ID(1:CMS后台，2:Lapp前端)
        /// </summary>
        public int SiteID { get; set; }

        /// <summary>
        /// 应用ID
        /// </summary>
        [MongoDB.Bson.Serialization.Attributes.BsonElement(WAID)]
        public long WebApplicationID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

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
        public OAuthTempTicket()
        {
            SiteID = 1;
            CreateTime = DateTime.Now;
            UpdateTime = CreateTime;
        }
    }
}
