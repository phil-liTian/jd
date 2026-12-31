using Mc.ClientUser.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.BJHJ
{
    /// <summary>
    /// 荟聚积分抵扣规则
    /// </summary>
    public class IntegralDeductionRule : LBaseMPEntity
    {
        /// <summary>
        /// 活动名称
        /// </summary>
        public string ActivityName { get; set; }
        /// <summary>
        /// 活动描述
        /// </summary>
        public string ActivityDescription { get; set; }
        /// <summary>
        /// 活动开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ActivityBegin { get; set; }
        /// <summary>
        /// 活动结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ActivityEnd { get; set; }
        /// <summary>
        /// 是否有展示时间
        /// </summary>
        public bool HasShowTime { get; set; }
        /// <summary>
        /// 展示开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ShowTimeBegin { get; set; }
        /// <summary>
        /// 展示结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ShowTimeEnd { get; set; }
        /// <summary>
        /// 是否有可用时段【周】
        /// </summary>
        public bool HasAvailableWeek { get; set; }

        /// <summary>
        /// 可用时段【周】
        /// </summary>
        public List<DayOfWeek> WeekDays { get; set; }

        /// <summary>
        /// 是否有可用时段
        /// </summary>
        public bool HasAvailableTime { get; set; }
        /// <summary>
        /// 每日可用时段开始时间
        /// </summary>
        public string AvailableTimeBegin { get; set; }
        /// <summary>
        /// 每日可用时段开始时间
        /// </summary>
        public string AvailableTimeEnd { get; set; }
        /// <summary>
        /// 整单折扣比率
        /// </summary>
        public double OrderDeductionRatio { get; set; }
        /// <summary>
        /// 活动总金额
        /// </summary>
        public double ActivityTotalAmount { get; set; }
        /// <summary>
        /// 活动总笔数
        /// </summary>
        public int ActivitiesTotalNumber { get; set; }

        /// <summary>
        /// 是否单日总金额上限
        /// </summary>
        public bool HasSingeTotalAmountLimit { get; set; }
        /// <summary>
        /// 单日总金额上限
        /// </summary>
        public double? SingeTotalAmountLimit { get; set; }
        /// <summary>
        /// 当日累计抵扣金额
        /// </summary>
        public double SingeTotalAmount { get; set; }
        ///// <summary>
        ///// 当日剩余金额
        ///// </summary>
        //public double? SingeTotalAmountRemaining { get; set; }
        /// <summary>
        /// 累计到昨天的剩余金额
        /// </summary>
        public double YesterdayTotalAmountRemaining { get; set; }
        /// <summary>
        /// 累计订单已抵扣金额
        /// </summary>
        public double OrderTotalAmount { get; set; }
        /// <summary>
        /// 是否单日总笔数上限
        /// </summary>
        public bool HasSingeTotalNumberLimit { get; set; }
        /// <summary>
        /// 单日总笔数上限
        /// </summary>
        public int? SingeTotalNumberLimit { get; set; }
        /// <summary>
        /// 当日抵扣笔数
        /// </summary>
        public int SingeTotalCount { get; set; }
        ///// <summary>
        ///// 当日剩余笔数
        ///// </summary>
        //public int? SingeTotalNumberRemaining { get; set; }
        /// <summary>
        /// 累计到昨天的剩余笔数
        /// </summary>
        public int YesterdayTotalNumberRemaining { get; set; }
        /// <summary>
        /// 累计已抵扣笔数
        /// </summary>
        public long OrderTotalCount { get; set; }
        /// <summary>
        /// 参与店铺
        /// </summary>
        public List<Shop> Shops { get; set; }
        /// <summary>
        /// 等级规则
        /// </summary>
        public List<CardRule> CardRules { get; set; }

        /// <summary>
        /// 付费会员
        /// </summary>
        public bool PayingMember { get; set; }
        /// <summary>
        /// 倍数
        /// </summary>
        public double Multiple { get; set; }
        /// <summary>
        /// 规则状态
        /// 0冻结
        /// 1正常
        /// 新建的规则默认状态为0,需要在列表手动开启
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 最后订单时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LastOrderTime { get; set; }

    }
    /// <summary>
    /// 可用时段【周】
    /// </summary>
    public class WeekDay
    {
        /// <summary>
        /// 周几
        /// </summary>
        public DayOfWeek Week { get; set; }
    }
    /// <summary>
    /// 店铺信息
    /// </summary>
    public class Shop
    {
        /// <summary>
        /// 商户id
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
    }
    /// <summary>
    /// 会员等级规则
    /// </summary>
    public class CardRule
    {
        /// <summary>
        /// 卡等级
        /// </summary>
        public long CardId { get; set; }
        /// <summary>
        /// 卡名称
        /// </summary>
        public string CardTitle { get; set; }
        /// <summary>
        /// 抵现比例
        /// </summary>
        public double CashInRatio { get; set; }
        /// <summary>
        /// 抵现笔数限制
        /// </summary>
        public int CashNumberLimit { get; set; }
        /// <summary>
        /// 单店笔数限制
        /// </summary>
        public int SingleShopNumberLimit { get; set; }
        /// <summary>
        /// 抵现金额限制
        /// </summary>
        public double CreditLimit { get; set; }
        /// <summary>
        /// 单店金额限制
        /// </summary>
        public double SingleShopCreditLimit { get; set; }
        /// <summary>
        /// 单笔最低抵扣金额
        /// </summary>
        public double SingleMinDeductionAmount { get; set; }
        /// <summary>
        /// 单笔最高抵扣金额
        /// </summary>
        public double SingleMaxDeductionAmount { get; set; }
    }
}
