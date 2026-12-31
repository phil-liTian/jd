
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 勋章优惠活动
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberActivity : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 是否开启预算
        /// </summary>
        public bool OpenBudget { get; set; }

        /// <summary>
        /// 总预算(单位:分)
        /// </summary>
        public long TotalBudget { get; set; }

        /// <summary>
        /// 剩余预算（单位：分），当商户没有分配预算时使用该字段
        /// </summary>
        public long RemainBudget { get; set; }


        /// <summary>
        /// 已使用预算(单位:分) 
        /// </summary>
        public long UsedBudget { get; set; }

        /// <summary>
        /// 活动预算说明
        /// </summary>
        public string BudgetDesc { get; set; }

        /// <summary>
        /// 优惠叠加配置
        /// </summary>
        public List<PromotionFlodType> FoldConfigList { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public MemberActivityType ActivityType { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BeginTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }


        /// <summary>
        /// 参与类型 1 商品 2 商户
        /// </summary>
        public MedalJoinType JoinType { get; set; }

        /// <summary>
        /// 参与商户或商品集合
        /// </summary>
        public List<MemberJoinItem> JoinItems { get; set; }

        /// <summary>
        /// 规则类型
        /// </summary>
        public MedalRuleType RuleType { get; set; }

        /// <summary>
        /// 是否上线： true|已上线，false|已下线
        /// </summary>
        public bool IsOnline { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 无参构造函数
        /// </summary>
        public MemberActivity() {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            ActivityType = MemberActivityType.Medal;
            JoinType = MedalJoinType.Product;
            IsOnline = false;
        }
    }
}
