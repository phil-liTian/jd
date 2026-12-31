using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class XTDParkBonusSetting : IAutoIncr<long>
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
        /// 积分 是否智选
        /// </summary>
        public bool IsIntellegent { get; set; }

        /// <summary>
        /// 积分 是否0元限制
        /// </summary>
        public bool BonusZeroLimit { get; set; }

        /// <summary>
        /// 单车权益使用限制
        /// </summary>
        public int LimitRightsNum { get; set; }

        public List<ParkBonusRules> ParkBonusRulesList { get; set; }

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
        public bool IsLimitByCard { get; set; }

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
    /// 各种卡 规则设置
    /// </summary>
    public class XTDParkBonusCardRuleSet
    {
        /// <summary>
        /// 卡等级ID
        /// </summary>
        public long CardGradeID { get; set; }

        /// <summary>
        /// 卡等级名称
        /// </summary>
        public string CardGradeName { get; set; }

        /// <summary>
        /// 会员每日可使用次数
        /// </summary>
        public int UsedDailyLimit { get; set; }
    }
}
