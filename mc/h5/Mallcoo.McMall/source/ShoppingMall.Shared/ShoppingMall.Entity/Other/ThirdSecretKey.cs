using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 第三方接口 秘钥
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ThirdSecretKey : Repository.IEntity.IAutoIncr<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 接口类型
        /// </summary>
        public ThirdApiType ApiType { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 公钥
        /// </summary>
        public string Pub_Key { get; set; }

        /// <summary>
        /// 私钥
        /// </summary>
        public string Pri_Key { get; set; }

        /// <summary>
        /// AccessToken
        /// </summary>
        public string Access_Token { get; set; }

        /// <summary>
        /// RefreshToken
        /// </summary>
        public string Refresh_Token { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? Expire_Time { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }


        /// <summary>
        ///记录更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 无参构造函数
        /// </summary>
        public ThirdSecretKey()
        {
            CreateTime = DateTime.Now;
        }
    }
}
