using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository.IEntity;
using MongoDB.Bson.Serialization.Attributes;

namespace WuYue.WeChat.Entity
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class WeChatAccessToken : BaseEntity<long>
    {
        /// <summary>
        /// 1订阅号,2服务号
        /// </summary>
        public int WeChatType { get; set; }

        public string Access_Token { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LastUpdateTime { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpireTime { get; set; }
    }
}
