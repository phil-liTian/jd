using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity.Log
{
    /// <summary>
    /// 接口耗时记录日志实体
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ElapsedTimeLog : IEntity<string>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        //[BsonIgnoreIfDefault]
        public string ID { get; set; }

        /// <summary>
        /// 标识
        /// </summary>
        public string TraceID { get; set; }

        /// <summary>
        /// 关联的唯一ID（券ID、券模板ID等）
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 关联类别名（接口名、表名、Job名等）
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 耗时（单位：毫秒）
        /// </summary>
        public long Time { get; set; }

        /// <summary>
        /// 操作描述
        /// </summary>
        public string OperatingMsg { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ElapsedTimeLog()
        {
            CreateTime = DateTime.Now;
        }
    }
}
