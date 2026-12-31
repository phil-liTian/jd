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
    /// 用户令牌
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserToken : Repository.IEntity.IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// token类型
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public UserToken()
        {
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="type"></param>
        /// <param name="token"></param>
        /// <param name="updateTime"></param>
        public UserToken(long uid, int type, string token, DateTime updateTime)
        {
            this.UID = uid;
            this.Type = type;
            this.Token = token;
            this.UpdateTime = updateTime;
        }
    }
}
