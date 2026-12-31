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
    /// 认证令牌
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AuthToken : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// Token
        /// </summary>
        public string Token { get; set; }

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
        /// 构造函数
        /// </summary>
        public AuthToken()
        {
            UpdateTime = DateTime.Now;
            Timeout = GetDefaultTimeout();
        }

        /// <summary>
        /// 获取默认过期时间
        /// </summary>
        /// <returns></returns>
        public long GetDefaultTimeout()
        {
            return Convert.ToInt64(TimeSpan.FromDays(90).TotalSeconds);
        }
    }
}
