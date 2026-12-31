using Mc.Custom.Enum;
using Mc.Custom.Enum.LD;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YYWL
{
    /// <summary>
    /// 数据同步时间
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class DataSyncTime : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 同步表
        /// </summary>
        public string Table { get; set; }

        /// <summary>
        /// 首次同步时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FirstTime { get; set; }

        /// <summary>
        /// 最后一次同步时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LastTime { get; set; }
    }
}
