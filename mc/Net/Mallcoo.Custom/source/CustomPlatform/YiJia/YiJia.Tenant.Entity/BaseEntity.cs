using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiJia.Tenant.Entity
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class BaseEntity<T> : IEntity<T>
    {
        [BsonId]
        public T ID { get; set; }

        public long MallID { get; set; }
    }

    [Serializable]
    [BsonIgnoreExtraElements]
    public class BaseWeChatStatisticsEntity<T> : BaseEntity<T>
    {
        /// <summary>
        /// 数据时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Date { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? CreateTime { get; set; }
        /// <summary>
        /// 1订阅号,2服务号
        /// </summary>
        public int WeChatType { get; set; }

    }
}
