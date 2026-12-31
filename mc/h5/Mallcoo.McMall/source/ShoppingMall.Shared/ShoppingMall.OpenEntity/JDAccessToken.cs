using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.OpenEntity
{
    /// <summary>
    /// 京东江湖商品接口AccessToken
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JDAccessToken : IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 调接口使用
        /// </summary>
        public string AccessToken { get; set; }

        /// <summary>
        /// AccessToken 过期时，刷新使用
        /// </summary>
        public string RefreshToken { get; set; }
        
        
        /// <summary>
        /// accessToken 的过期时间，毫秒级别,有效期 24 小时
        /// </summary>
        public string AccessTokenExpireTime { get; set; }

        /// <summary>
        /// refreshToken 的过期时间，毫秒级别
        /// </summary>
        public string RefreshTokenExpireTime { get; set; }
        
        /// <summary>
        /// 失败原因
        /// </summary>
        public string ResultMessage { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }
    }
}
