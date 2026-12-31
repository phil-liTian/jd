using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Store
{
    /// <summary>
    /// 商户提货时间配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopPickUpTimeConfig : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 集团ID（暂不使用）
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 每日最早可提货时间
        /// </summary>
        public TimeSpan EarliestTime { get; set; }

        /// <summary>
        /// 每日最晚可提货时间
        /// </summary>
        public TimeSpan LatestTime { get; set; }

        /// <summary>
        /// 预约提货最长时段 0 表示当天
        /// </summary>
        public int LongestPeriod { get; set; }

        /// <summary>
        /// 提货时段最小间隔 单位 分钟
        /// </summary>
        public int ShortestInterval { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

    }
}
