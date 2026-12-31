
using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 积分Pro配置表
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class MemberProSetting : IAutoIncr<long>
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
        /// 权益可发放
        /// </summary>
        public bool IsSendByOther { get; set; }

        /// <summary>
        /// 是否按会员卡等级配置
        /// </summary>
        public bool IsLimitByCard { get; set; }

        /// <summary>
        /// 等级配置详细
        /// </summary>
        public List<MemberProConfig> MemberProConfigs { get; set; }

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
    }

    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class MemberProConfig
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
        /// 是否开启
        /// </summary>
        public bool IsOpen { get; set; }

        /// <summary>
        /// 使用类型  0:金额|1:时长
        /// </summary>
        public int LimitType { get; set; }

        /// <summary>
        /// 优惠金额（分）/ 优惠时长（分钟）
        /// </summary>
        public int LimitNumber { get; set; }

        /// <summary>
        /// 周期类型  0:不限|1:日|2:周|3:月
        /// </summary>
        public int CycleType { get; set; }

        /// <summary>
        /// 设定周期次数/0不限
        /// </summary>
        public int CycleNumber { get; set; }

        /// <summary>
        /// 设定限制次数/0不限
        /// </summary>
        public int MaxNumber { get; set; }

        /// <summary>
        /// 优惠项展示文案
        /// </summary>
        public string Desc { get; set; }
    }
}
