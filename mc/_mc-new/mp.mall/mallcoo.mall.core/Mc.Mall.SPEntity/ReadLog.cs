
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
    public class ReadLog : IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public ReadType Type { get; set; }

        /// <summary>
        /// UID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

         ///<summary>
        ///最后阅读时间
         ///</summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LastReadTime { get; set; }
        public ReadLog() { }
    }
}
