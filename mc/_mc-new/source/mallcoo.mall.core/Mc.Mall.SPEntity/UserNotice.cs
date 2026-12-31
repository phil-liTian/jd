
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
     [BsonIgnoreExtraElements]
    public class UserNotice : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 消息类型
        /// </summary>
        public NoticeType NoticeType { get; set; }
        /// <summary>
        /// 发送时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime;

        /// <summary>
        /// 阅读状态(0:未读,1:已读)
        /// </summary>
        public int ReadStatus { get; set; }

        /// <summary>
        /// 阅读时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ReadTime { get; set; }

        /// <summary>
        /// 默认为正常状态，删除状态不显示
        /// </summary>
        public Status Status { get; set; }



    }
}
