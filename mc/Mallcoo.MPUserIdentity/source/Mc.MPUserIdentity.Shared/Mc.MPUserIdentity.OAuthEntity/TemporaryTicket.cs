using Mc.MPUserIdentity.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.OAuthEntity
{
    /// <summary>
    /// 临时票据表
    /// </summary>
    public class TemporaryTicket : IEntity<string>
    {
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
        /// 应用ID
        /// </summary>
        [MongoDB.Bson.Serialization.Attributes.BsonElement("WAID")]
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
        public TemporaryTicket()
        {
            CreateTime = DateTime.Now;
            UpdateTime = CreateTime;
        }
    }
}
