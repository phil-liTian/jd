using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.Entity
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class MallInfo : BaseEntity<long>, IAutoIncr<long>
    {
        public string MallName { get; set; }
        public string PinYin { get; set; }

        /// <summary>
        /// 是否有订阅号
        /// </summary>
        public bool HasSub { get; set; }
        /// <summary>
        /// 订阅号
        /// </summary>
        public string SubAppID { get; set; }
        /// <summary>
        /// 订阅号
        /// </summary>
        public string SubAppSecret { get; set; }


        public long CreatorID { get; set; }
        public string Creator { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        public long UpdatorID { get; set; }
        public string Updator { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }

    }
}
