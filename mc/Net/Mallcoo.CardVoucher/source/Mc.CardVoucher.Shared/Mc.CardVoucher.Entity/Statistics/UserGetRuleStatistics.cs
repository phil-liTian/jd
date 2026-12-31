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
    /// 用户领取券数量统计（券模板维度）表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserGetRuleStatistics : IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 券渠道（PlatformType枚举）
        /// </summary>
        public int PlatformType { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 券模板ID（CouponCenterRuleID）
        /// </summary>
        public long RuleID { get; set; }

        /// <summary>
        /// 发券数量
        /// </summary>
        public long Count { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
