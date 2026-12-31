using Mc.CardVoucher.Enum.Basic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity.Statistics
{
    /// <summary>
    /// 发券统计（每日）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DailySendCouponStatistics : IEntity<string>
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
        /// 券模板ID（CardVoucherRule.ID）
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 发券数量
        /// </summary>
        public long Count { get; set; }

        /// <summary>
        /// 日期的天数
        /// </summary>
        public long CreateTimeCount { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 统计类别
        /// </summary>
        public StatisticsType StatisticsType { get; set; }

        /// <summary>
        /// 唯一值
        /// </summary>
        public string Only { get; set; }
    }
}
