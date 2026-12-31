using Mc.Incentive.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity.Log
{
    /// <summary>
    /// 操作日志实体
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OperatingLog : IEntity<string>
    {
        /// <summary>
        /// 日志ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 集团ID【集团层有值】
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 日志类型
        /// </summary>
        public LogType Type { get; set; }

        /// <summary>
        /// 表名
        /// </summary>
        public string TableName { get; set; }

        /// <summary>
        /// 操作之前的内容(存储实体)
        /// </summary>
        public object ContentBefore { get; set; }

        /// <summary>
        /// 操作之后的内容(存储实体)
        /// </summary>

        public object ContentAfter { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperatingID { get; set; }

        /// <summary>
        /// 操作人姓名
        /// </summary>
        public string OperatingName { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperatingTime { get; set; }

        /// <summary>
        /// 系统报错信息
        /// </summary>
        public string SysErrorMsg { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public OperatingLog()
        {
            OperatingTime = DateTime.Now;
        }
    }
}
