using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 消息授权记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MsgAuthRecord : IEntity<string>
    {
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 关联ID
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 订阅授权ID
        /// </summary>
        public string AuthID { get; set; }

        /// <summary>        
        /// 创建时间        
        /// </summary>        
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>        
        /// 修改时间        
        /// </summary>        
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
