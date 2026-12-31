using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.BI.Enum;

namespace WuYue.BI.Entity
{

    /// <summary>
    /// 停车场车流统计
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ParkLotTrafficStatistics :BaseParkInfo, IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Date { get; set; }

        /// <summary>
        /// 供应商
        /// </summary>
        public Supplier Supplier { get; set; }

        /// <summary>
        /// 是否免费
        /// </summary>
        public bool IsFree { get; set; }

        /// <summary>
        /// 进场数量
        /// </summary>
        public int InCount { get; set; }

        /// <summary>
        /// 出场数量
        /// </summary>
        public int OutCount { get; set; }

        /// <summary>
        /// 空车位数
        /// </summary>
        public int EmptyCount { get; set; }

        /// <summary>
        /// 总车位数
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 最后一次更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
