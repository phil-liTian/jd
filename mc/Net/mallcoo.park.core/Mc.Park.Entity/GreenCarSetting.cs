
using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 新能源车优惠配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class GreenCarSetting : IAutoIncr<long>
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
        /// 是否智选
        /// </summary>
        public bool IsIntellegent { get; set; }

        /// <summary>
        /// 新能源车配置
        /// </summary>
        public  List<EVConfig>  EVConfig { get; set; }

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
    public class EVConfig
    {
        /// <summary>
        /// 车类型
        /// </summary>

        public CarType CarType { get; set; }

        /// <summary>
        /// 优惠对象配置
        /// </summary>

        public List<FreeTargetConfig> FreeTargetConfigs { get; set; }

    }

    /// <summary>
    /// /
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class FreeTargetConfig
    {
        /// <summary>
        /// 优惠对象
        /// </summary>
        public FreeTarget FreeTarget { get; set; }
        /// <summary>
        /// 优惠类型
        /// </summary>
        public MallAllowanceType MallAllowanceType { get; set; }

        /// <summary>
        /// 优惠时间/分钟
        /// </summary>
        public double FreeTime { get; set; }

        /// <summary>
        /// 优惠金额/分
        /// </summary>
        public double FreeAmount { get; set; }

        /// <summary>
        /// 优惠频次（0/每日一次，1|不限制使用）
        /// </summary>
        public int FreeFrequency { get; set; }
    }
}
