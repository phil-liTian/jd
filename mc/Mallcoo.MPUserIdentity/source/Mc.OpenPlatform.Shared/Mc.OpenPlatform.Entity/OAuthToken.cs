using Mc.OpenPlatform.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Entity
{
    /// <summary>
    /// 令牌表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OAuthToken : IEntity<string>
    {
        public const string WAID = "WAID";

        /// <summary>
        /// 令牌ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// Token
        /// </summary>
        public string Token { get; set; }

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
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 站点ID(1:CMS后台，2:Lapp前端)
        /// </summary>
        public int SiteID { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public OAuthToken()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = CreateTime;
            SiteID = 1;
        }
    }
}
