using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    /// <summary>
    /// 每日核销统计
    /// </summary>
    [Obsolete("即将废弃，改为DailyVerifyStatisticsV2表")]
    public class DailyVerifyStatistics : IEntity<string>
    {
        /// <summary>
        /// 自动增长列
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 用户ID 后端用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 核销数量
        /// </summary>
        public long Count { get; set; }

        /// <summary>
        /// 撤销核销数量
        /// </summary>
        public long CancelCount { get; set; }

        /// <summary>
        /// 日期的天数
        /// </summary>
        public long CreateTimeCount { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }
}
