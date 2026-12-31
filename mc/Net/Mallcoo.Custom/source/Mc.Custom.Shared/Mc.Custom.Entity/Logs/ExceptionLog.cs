using Mc.Custom.Enum.Logs;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Logs
{
    /// <summary>
    /// 通用异常日志记录表
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ExceptionLog : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 业务类型
        /// </summary>
        public BusinessLogType Type { get; set; }

        /// <summary>
        /// 业务名称
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 异常信息
        /// </summary>
        public string Exception { get; set; }

        /// <summary>
        /// 异常堆栈信息
        /// </summary>
        public string StackTrace { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }
}
