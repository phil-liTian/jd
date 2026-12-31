using Mc.Custom.Entity.HGY;
using Mc.Custom.Enum.SVC;
using Mc.Custom.Enum.Upgrade;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Upgrade
{
    /// <summary>
    /// 会员卡自动升级配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class UpgradeConfig : IAutoIncr<long>
    {
        /// <summary>
        ///  ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        #region 普通升级策略
        /// <summary>
        /// 普通升级策略
        /// </summary>
        public List<CommonPolicy> CommonPolicys { get; set; } = new List<CommonPolicy>();
        #endregion

        #region 特殊商户升级策略
        /// <summary>
        /// 特殊商户升级策略
        /// </summary>
        public List<SpecialPolicy> SpecialPolicys { get; set; } = new List<SpecialPolicy>();
        #endregion

        #region 会员特殊积分规则
        /// <summary>
        /// 会员特殊积分规则
        /// </summary>
        public List<SpecialBonusRule> SpecialBonusRules { get; set; } = new List<SpecialBonusRule>();
        #endregion

        #region 单笔消费多倍积分
        /// <summary>
        /// 单笔消费多倍积分规则
        /// </summary>
        public List<SingleConsumption> SingleConsumptionRules { get; set;} = new List<SingleConsumption>();


        #endregion

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; } = Status.Normal;

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; } = DateTime.Now;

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
        public DateTime UpdateTime { get; set; } = DateTime.Now;

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
    }


    public class CommonPolicy {

        /// <summary>
        /// 单笔消费金额
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 原卡级别
        /// </summary>
        public ComItem OldCardType { get; set; }

        /// <summary>
        /// 升级卡级别
        /// </summary>
        public ComItem NewCardType { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? BeginTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EndTime { get; set; }
    }


    public class SpecialPolicy : CommonPolicy
    {
        /// <summary>
        /// 消费金额限制类型
        /// </summary>
        public AmountType AmountType { get; set; } = AmountType.Unlimited;

        /// <summary>
        /// 商户
        /// </summary>
        public List<ShopItem> Shops { get; set; }
    }

    public class SingleConsumption
    {
        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? BeginTime { get; set;}
        /// <summary>
        /// 结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EndTime { get; set; }
        /// <summary>
        /// 商户
        /// </summary>
        public List<ShopItem> Shops { get; set; }
        /// <summary>
        /// 单笔消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 倍数
        /// </summary>
        public Multiple Multiple { get; set; } = Multiple.Two;
        /// <summary>
        /// 积分上限
        /// </summary>
        public double LimitBonus { get; set; }
        /// <summary>
        /// 总上限名额
        /// </summary>
        public int TotalLimit { get; set; }
        /// <summary>
        /// 是否包含基础积分
        /// 0不包含、1包含
        /// </summary>
        public int HasBasics { get; set; }
        /// <summary>
        /// 每周上限名额
        /// </summary>
        public int WeekLimit { get; set; }
        /// <summary>
        /// 标识id
        /// </summary>
        public long Id { get; set; }
    }



    public class ShopItem
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
    }

    public class SpecialBonusRule
    {
        /// <summary>
        /// 积分规则类型
        /// </summary>
        public BonusRuleType RuleType { get; set; } = BonusRuleType.BirthdayBonusRule;

        /// <summary>
        /// 倍数
        /// </summary>
        public Multiple Multiple { get; set; } = Multiple.Two;

        /// <summary>  
        /// 卡级别
        /// </summary>
        public ComItem CardType { get; set; }

        /// <summary>
        /// 积分上限
        /// </summary>
        public double LimitBonus { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }
}
