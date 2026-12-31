using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.AuthEntity
{
    /// <summary>
    /// 临时认证票据
    /// </summary>
    public class TempAuthTicket : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 票据
        /// </summary>
        public string Ticket { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 站点ID（1.CMS站点）
        /// </summary>
        public int SiteID { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 过期时间（秒）
        /// </summary>
        public long Timeout { get; set; }

        /// <summary>
        /// 默认构造
        /// </summary>
        public TempAuthTicket()
        {
            UpdateTime = DateTime.Now;
        }
    }
}
