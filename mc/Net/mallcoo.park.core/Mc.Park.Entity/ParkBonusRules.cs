using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Mc.Park.Enum;


namespace Mc.Park.Entity
{
    [BsonIgnoreExtraElements]
    public class ParkBonusRules
    {
        #region 新版积分兑换 liukang 2017/6/5
        /// <summary>
        ///自增主键
        /// </summary>
        public long BonusRulesID { get; set; }

        /// <summary>
        /// 规则生效时间段
        /// </summary>
        public BonusConvertTimeType BonusConvertTimeType { get; set; }

        /// <summary>
        /// 固定起始时段
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PlanStartTime { get; set; }

        /// <summary>
        /// 固定结束时段
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PlanEndTime { get; set; }

        /// <summary>
        /// 积分抵扣类型 0|积分抵扣金额  1|积分抵扣时长
        /// </summary>
        public int DeductionType { get; set; }

        /// <summary>
        /// 积分换算规则 多少积分换算X 金额|时长(积分)
        /// </summary>
        public double NewBonusConvertRules { get; set; }

        /// <summary>
        /// 积分换算规则 多少积分换算X元(元)
        /// </summary>
        public double NewBonusConvertUnit { get; set; }

        /// <summary>
        /// 积分换算规则 多少积分换算X时长数
        /// </summary>
        public double NewBonusConvertTime { get; set; }

        /// <summary>
        /// 积分换算规则 多少积分换算X时长(0：分钟|1：小时)
        /// </summary>
        public int NewBonusConvertTimeUnit { get; set; }

        /// <summary>
        /// 是否开启最小兑换单位
        /// </summary>
        public bool NewIsOpenBonusUnit { get; set; }

        /// <summary>
        /// 最小兑换单位（积分）
        /// </summary>
        public double LeastBonus { get; set; }

        /// <summary>
        /// 积分使用限制  0:每天x次|1:不限
        /// </summary>
        public int BonusLimitType { get; set; }

        /// <summary>
        /// 积分使用限制 设定每天次数
        /// </summary>
        public int Number { get; set; }

        /// <summary>
        /// 用户最多可使用积分
        /// </summary>
        public double MaxBonbus { get; set; }

        /// <summary>
        /// 积分规则配置状态
        /// </summary>
        public Status BonusRulesStatus { get; set; }
        #endregion

        public ParkBonusRules(long bonusRulesID, BonusConvertTimeType bonusConvertTimeType, DateTime? planStartTime, DateTime? planEndTime, double maxBonbus, double leastBonus, double newBonusConvertTime, double newBonusConvertRules, int deductionType = 0, double newBonusConvertUnit = 1
            , bool newIsOpenBonusUnit = false, int bonusLimitType = 1, int number = 1, Status bonusRulesStatus = Status.Normal,int newBonusConvertTimeUnit=0)
        {
            BonusRulesID = bonusRulesID;
            BonusConvertTimeType = bonusConvertTimeType;
            PlanStartTime = planStartTime.Value;
            PlanEndTime = planEndTime.Value;
            DeductionType = deductionType;
            NewBonusConvertRules = newBonusConvertRules;
            NewBonusConvertUnit = newBonusConvertUnit;
            NewBonusConvertTime = newBonusConvertTime;
            NewIsOpenBonusUnit = newIsOpenBonusUnit;
            LeastBonus = leastBonus;
            MaxBonbus = maxBonbus;
            BonusLimitType = bonusLimitType;
            Number = number;
            BonusRulesStatus = bonusRulesStatus;
            NewBonusConvertTimeUnit = newBonusConvertTimeUnit;
        }
    }
}
