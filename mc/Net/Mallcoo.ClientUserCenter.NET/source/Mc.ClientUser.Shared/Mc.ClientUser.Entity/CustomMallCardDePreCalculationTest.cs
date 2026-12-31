
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 定制会员降级预计算测试表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomMallCardDePreCalculationTest : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 等级变更规则ID
        /// </summary>
        public long GradeChangeRuleID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 会员姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 会员卡等级名称(调整后)
        /// </summary>
        public string TitleAfter { get; set; }
        /// <summary>
        /// 会员卡等级ID（调整后）
        /// </summary>
        public long CardTypeAfterID { get; set; }

        /// <summary>
        /// 会员卡等级名称（调整前）
        /// </summary>
        public string TitleBefore { get; set; }
        /// <summary>
        /// 会员卡等级ID（调整前）
        /// </summary>
        public long CardTypeBeforeID { get; set; }
        /// <summary>
        /// 当前累计消费金额
        /// </summary>
        public double TotalAmount { get; set; }
        /// <summary>
        /// 变更为当前等级时间
        /// </summary>
        public DateTime GradeChangeTime { get; set; }
        /// <summary>
        /// 最后一次消费时间
        /// </summary>
        public DateTime LastTradeTime { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
