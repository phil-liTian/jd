
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 消费积分规则（标准版的积分规则，区别于项目版 by liangjuntang 2015.10.13）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MBonusRule : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 规则名称
        /// </summary>
        public string RuleName { get; set; }

        /// <summary>
        ///规则层级
        /// </summary>
        public MBonusRuleLevel RuleLevel { get; set; }

        /// <summary>
        /// 生效日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EffectiveTime { get; set; }

        /// <summary>
        /// 换算规则是否为简易模式：true为简易模式，false为高级模式
        /// </summary>
        public bool IsSimpleRuleMode { get; set; }

        /// <summary>
        ///积分计算方式
        /// </summary>
        public MBonusComputingMode ComputingMode { get; set; }

        /// <summary>
        /// 会员卡类型（如金卡、银卡等）
        /// </summary>
        public List<MemberCardMBonusRule> MemberCardMBonusRuleList { get; set; }


        /// <summary>
        ///业态IDList
        /// </summary>
        public List<long> MallCategoryIDList { get; set; }

        /// <summary>
        ///商户IDList
        /// </summary>
        public List<long> ShopIDList { get; set; }

        /// <summary>
        /// 积分规则明细
        /// </summary>
        public List<MBonusRuleItem> RuleItemList { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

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


         /// <summary>
        /// 构造函数
        /// </summary>
        public MBonusRule()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            IsSimpleRuleMode = true;
        }
    }

    /// <summary>
    /// 消费积分规则明细
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MBonusRuleItem
    {
        /// <summary>
        /// 序号：1,2,3,4
        /// </summary>
        public long ID;

        /// <summary>
        /// 规则ID
        /// </summary>
        public long MBonusRuleID;

        /// <summary>
        /// 单笔销售金额（左开>）
        /// </summary>
        public double? BeginTotalAmount;

        /// <summary>
        /// 单笔销售金额（右闭<=）
        /// </summary>
        public double? EndTotalAmount;

        /// <summary>
        /// 单位
        /// </summary>
        public double Unit;

        /// <summary>
        /// 单位积分（每消费x钱获得y积分，x就是单位，y就是单位积分）
        /// </summary>
        public double Bonus;
    }

    [BsonIgnoreExtraElements]
    public class MemberCardMBonusRule
    {

        /// <summary>
        /// 会员卡ID
        /// </summary>
        public long MemberCardConfigID { get; set; }

        /// <summary>
        /// 倍率
        /// </summary>
        public double Multiple { get; set; }
    }
}
