using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 定制积分Pro配置表
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class TimeLimitBonusProSetting : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 是否智选
        /// </summary>
        public bool IsIntellegent { get; set; }

        /// <summary>
        /// 0元限制
        /// </summary>
        public bool BonusZeroLimit { get; set; }

        /// <summary>
        /// 配置目录
        /// </summary>
        public  List<TimeLimitBonusProConfig>  BonusProConfigs { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 是否开启权益使用限制
        /// </summary>
        public bool IsLimitRight { get; set; }

        /// <summary>
        /// 权益是否开启限制规则
        /// </summary>
        public bool IsLimitByCardRight { get; set; }

        /// <summary>
        /// 统一限制次数
        /// </summary>
        public int LimitUserRightsNum { get; set; }

        /// <summary>
        /// 卡等级配置使用次数
        /// </summary>
        public List<XTDParkBonusCardRuleSet> XTDParkBonusCardRuleSetList { get; set; }

        /// <summary>
        /// 是否开启单车牌权益使用限制
        /// </summary>
        public bool IsLimitPlateNoRight { get; set; }

        /// <summary>
        /// 是否开启每天几次使用限制
        /// </summary>
        public bool IsUsedPlateNoDailyLimit { get; set; }

        /// <summary>
        /// 权益是否开启每天几次限制规则
        /// </summary>
        public int UsedPlateNoDailyLimit { get; set; }

        /// <summary>
        /// 是否开启会员每天/每月几次使用限制
        /// </summary>
        public bool IsLimitPlateNoDailyLimit { get; set; }

        /// <summary>
        /// 每天允许会员数
        /// </summary>
        public int LimitPlateNoDailyLimit { get; set; }

        /// <summary>
        /// 每月允许会员数
        /// </summary>
        public int LimitPlateNoMonthLimit { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class TimeLimitBonusProConfig
    {
        /// <summary>
        /// 配置项唯一ID
        /// </summary>
        public string ConfigID { get; set; }

        /// <summary>
        /// 配置名称
        /// </summary>
        public string DiscountName { get; set; }
        /// <summary>
        /// 序号
        /// </summary>
        public int OrderIndex { get; set; }
        /// <summary>
        /// 有效期类型 1|长期优惠, 2|定期优惠，3|周期优惠
        /// </summary>
        public DateValidityType DateValidityType { get; set; }

        /// <summary>
        /// 周期规则 （周期优惠时需要设置）1|法定节假日，2|工作日,3|指定星期
        /// </summary>
        public ConvertTimeType ConvertTimeType { get; set; }

        /// <summary>
        /// 固定起始时段 （定期优惠时需要设置）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 固定结束时段 （定期优惠时需要设置）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 星期配置 （周期规则=指定星期时需要设置） DayOfWeek 0-7|星期1-星期7（星期天）
        /// </summary>
        public List<int> Days { get; set; }

        /// <summary>
        /// 积分使用限制  0:不限|1:限制
        /// </summary>
        public int BonusLimitType { get; set; }

        /// <summary>
        /// 积分使用限制 设定每天抵扣次数/0不限
        /// </summary>
        public int MaxNumber { get; set; }

        /// <summary>
        /// 积分使用限制 设定每天积分抵扣最多上限/0不限
        /// </summary>
        public double MaxBonbus { get; set; }
        
        /// <summary>
        /// 积分抵扣单位0金额，1积分
        /// </summary>
        public int BonusDeduceUnit { get; set; }

        /// <summary>
        /// 按会员卡等级配置
        /// </summary>
        public bool IsLimitByCard { get; set; }

        /// <summary>
        /// 积分使用限制
        /// </summary>
        public List<TimeLimitSet> LimitSets { get; set; }

        /// <summary>
        /// 积分优惠配置
        /// </summary>
        public List<CardScoreSet> CardScoreSetList { get; set; }

    }

    /// <summary>
    /// 积分使用限制
    /// </summary>
    public class TimeLimitSet
    {
        /// <summary>
        /// 卡等级ID
        /// </summary>
        public long CardGradeID { get; set; }

        /// <summary>
        /// 卡等级名称
        /// </summary>
        public string CardGradeTitle { get; set; }

        /// <summary>
        /// 积分使用限制  0:不限|1:限制
        /// </summary>
        public int BonusLimitType { get; set; }

        /// <summary>
        /// 积分使用限制 设定停车时长每满1小时，抵扣金额上限
        /// </summary>
        public int MaxUpperAmount { get; set; }

        /// <summary>
        /// 积分使用限制 设定每天抵扣次数/0不限
        /// </summary>
        public int MaxNumber { get; set; }

        /// <summary>
        /// 积分使用限制 设定每天积分抵扣最多上限/0不限
        /// </summary>
        public double MaxBonbus { get; set; }
    }
}
