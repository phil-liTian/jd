using Mc.Tuan.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.Tuan.Entity.Tuan
{
    /// <summary>
    /// 团购订单扩展表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderExtend : IEntity<string>
    {
        /// <summary>
        /// 主键  订单ID
        /// </summary>
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 买家留言
        /// </summary>
        public string BuyerMessage { get; set; }
        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 营销活动订单号
        /// </summary>
        public long MarketingOrderId { get; set; }

        /// <summary>
        /// 营销活动Id，注意这边的差异，在marketing那边activityRule表示规则Id而非活动Id
        /// </summary>
        public List<long> ActivityRuleIds { get; set; }
        /// <summary>
        /// 限购扩展字段
        /// </summary>
        public BuyLimitExtend BuyLimitExtend { get; set; }

        /// <summary>
        /// 会员优惠价格
        /// </summary>
        public decimal MemberDiscountPrice { get; set; }
        /// <summary>
        /// 付费会员优惠价格
        /// </summary>
        public decimal PaidMemberDiscountPrice { get; set; }
        /// <summary>
        /// 是否支持分账
        /// </summary>
        public bool EnableShareProfit { get; set; }
        /// <summary>
        /// 团购自动分账开始时间
        /// </summary>
        public int AutoShareHours { get; set; }
        /// <summary>
        /// 分账状态
        /// </summary>
        public TuanShareStatus ShareStatus { get; set; }
        /// <summary>
        /// 资金冻结状态
        /// </summary>
        public FundFreezeStatus FreezeStatus { get; set; }
        /// <summary>
        /// 团购完结分账单号
        /// </summary>
        public string TuanFinishShareOrderId { get; set; }
        /// <summary>
        /// 支付中心完结分账单号
        /// </summary>
        public string PayFinishShareOrderId { get; set; }
        /// <summary>
        /// 完结分账时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FinishShareTime { get; set; }
    }

    public class BuyLimitExtend
    {
        /// <summary>
        /// 全局限购
        /// </summary>
        public bool GeneralDeducted { get; set; }
        /// <summary>
        /// 每日限购
        /// </summary>
        public bool DayDeducted { get; set; }
        /// <summary>
        /// 每周限购
        /// </summary>
        public bool WeekDeducted { get; set; }
        /// <summary>
        /// 每月限购
        /// </summary>
        public bool MonthDeducted { get; set; }
    }
}
