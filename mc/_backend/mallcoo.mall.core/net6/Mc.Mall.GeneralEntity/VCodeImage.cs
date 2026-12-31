using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository.IEntity;

namespace Mc.Mall.GeneralEntity
{
    /// <summary>
    /// 图形验证码图形表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class VCodeImage : IEntity<string>
    {
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }
        /// <summary>
        /// 图形验证码图片
        /// </summary>
        public string Image { get; set; }
    }
}
