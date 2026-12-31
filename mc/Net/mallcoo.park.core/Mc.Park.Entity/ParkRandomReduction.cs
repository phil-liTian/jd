
using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 随机立减规则
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ParkRandomReduction : IAutoIncr<long>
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
        /// 优惠前端显示名称
        /// </summary>
        public string DiscountName { get; set; }

        /// <summary>
        /// 仅通过其他业务系统发放
        /// </summary>
        public bool IsSendByOther { get; set; }

        /// <summary>
        /// 权益简介
        /// </summary>
        public string Desc { get; set; }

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

        #region 优惠配置

        /// <summary>
        /// 是否智选
        /// </summary>
        public bool IsIntellegent { get; set; }

        /// <summary>
        /// 不限： 0 ，DailyPerson: 1, Period: 2
        /// </summary>
        public int LimitType { get; set; }

        /// <summary>
        /// UnLimit=true,每人每天次数 xx次
        /// </summary>
        public int DailyPersonLimit { get; set; }

        /// <summary>
        /// UnLimit=true,活动期间多少次
        /// </summary>
        public int PeriodLimit { get; set; }

        /// <summary>
        /// 活动期间计算时间
        /// </summary>
        public DateTime PeriodLimitResetTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 可享用户类型 0:所有人.1:用户或会员
        /// </summary>
        public int UseType { get; set; }


        #endregion

        #region 创建更新信息及状态
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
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
        #endregion
    }

    /// <summary>
    /// 随机立减项
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class RandomItem : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 预算
        /// </summary>
        public int Budget { get; set; }

        /// <summary>
        /// 立减区间最小值
        /// </summary>
        public int BugdegMin { get; set; }

        /// <summary>
        /// 立减区间最大值
        /// </summary>
        public int BugdegMax { get; set; }

        /// <summary>
        /// 剩余预算（重置时注意修复）
        /// </summary>
        public int LeftBudget { get; set; }

        #region 创建更新信息及状态
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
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
        #endregion
    }

    /// <summary>
    /// 随机立减项统计数据
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class RandomItemBudgetData : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 随机立减项唯一值
        /// </summary>
        public string RandomItemID { get; set; }

        /// <summary>
        /// 累计金额
        /// </summary>
        public int Amount { get; set; }

        #region 创建更新信息及状态
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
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
        #endregion
        /// <summary>
        /// 
        /// </summary>
        public RandomItemBudgetData()
        {
            Status = Status.Normal;
            CreateTime = UpdateTime = DateTime.Now;
        }
    }
}
