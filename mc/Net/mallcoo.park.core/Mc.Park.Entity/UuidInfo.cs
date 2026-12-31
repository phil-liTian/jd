using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 未登录用户标识表
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class UuidInfo : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        ///  UUID 未登录用户标识，从用户中心获取
        /// </summary>
        public string UUID { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 无参构造，默认创建时间当前时间
        /// </summary>
        public UuidInfo()
        {
            CreateTime = DateTime.Now;
        }

    }
}
