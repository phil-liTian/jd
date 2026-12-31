using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mall.Entity
{
    /// <summary>
    /// 身份令牌
    /// </summary>
    [BsonIgnoreExtraElements]
    public class IdentityToken : Repository.IEntity.IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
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
        public SiteID SiteID { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 过期时间（秒）
        /// </summary>
        public long Timeout { get; set; }

        /// <summary>
        /// 默认构造
        /// </summary>
        public IdentityToken()
        {
            UpdateTime = DateTime.Now;
        }
    }


    /// <summary>
    /// 站点ID
    /// </summary>
    public enum SiteID : int
    {
        /// <summary>
        /// 各个CMS管理站点
        /// </summary>
        MallcooCMS = 1,

        /// <summary>
        /// 猫管家
        /// </summary>
        MallcooMobileCMS = 1
    }
}
