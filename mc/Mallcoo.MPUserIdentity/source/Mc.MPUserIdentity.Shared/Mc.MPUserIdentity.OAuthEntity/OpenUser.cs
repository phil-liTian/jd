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
    /// 存储第三方平台用户ID
    /// </summary>
    public class OpenUser : IEntity<string>
    {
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
        [MongoDB.Bson.Serialization.Attributes.BsonElement("WAID")]
        public long WebApplicationID { get; set; }
    }
}
