using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.OpenPlatform.Entity
{
    /// <summary>
    /// 开放平台关联用户信息
    /// </summary>
    public class OpenUser : IEntity<string>
    {
        public const string WAID = "WAID";

        /// <summary>
        /// 主建
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// OpenId
        /// </summary>
        public string OpenId { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 应用ID
        /// </summary>
        [MongoDB.Bson.Serialization.Attributes.BsonElement(WAID)]
        public long WebApplicationID { get; set; }

        /// <summary>
        /// 站点ID(1:CMS后台，2:Lapp前端)
        /// </summary>
        public int SiteID { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public OpenUser()
        {
            SiteID = 1;
        }
    }
}
