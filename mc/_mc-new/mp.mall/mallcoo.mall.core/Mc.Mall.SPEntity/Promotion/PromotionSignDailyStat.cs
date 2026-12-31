using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 每日活动报名及核销统计
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PromotionSignDailyStat : IEntity<string>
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
        /// 活动ID
        /// </summary>
        public long ActivityID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 报名数量
        /// </summary>
        public long SignCount { get; set; }

        /// <summary>
        /// 核销数量
        /// </summary>
        public long Count { get; set; }

        /// <summary>
        /// 日期的天数
        /// </summary>
        public long CreateTimeCount { get; set; }

        /// <summary>
        /// 统计类型，商场+活动+用户三个维度，如：111三个维度都统计，101商场+用户，110商场+活动等等
        /// </summary>
        public string StatType { get; set; }
        
        /// <summary>
        /// 更新日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
