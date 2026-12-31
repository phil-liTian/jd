using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity
{
    /// <summary>
    /// 做日志记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class LiteLog : IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 日志记录类型
        /// </summary>
        public string LogType { get; set; }

        /// <summary>
        /// 出现日志的来源
        /// </summary>
        public string LogSource { get; set; }

        /// <summary>
        /// 日志记录内容
        /// </summary>
        public object LogMessage { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
