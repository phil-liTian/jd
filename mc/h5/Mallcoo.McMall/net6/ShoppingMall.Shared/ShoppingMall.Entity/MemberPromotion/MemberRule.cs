using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Entity.MemberPromotion;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 会员权益活动规则
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberRule : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {

        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 活动Id
        /// </summary>
        public long ActivityId { get; set; }

        /// <summary>
        /// 勋章/卡级列表
        /// </summary>
        public List<MemberCondition> ConditionList { get; set; }

        /// <summary>
        /// 规则列表
        /// </summary>
        public List<MemberRuleItem> RuleList { get; set; }

        /// <summary>
        /// 满足条件 满多少 0表示无门槛
        /// </summary>
        public double ConditionPrice { get; set; }

        /// <summary>
        /// 优惠类型 1 金额  2 折扣
        /// </summary>
        public MedalPromotionType PromotionType { get; set; }


        /// <summary>
        /// 优惠金额/优惠折扣
        /// </summary>
        public double Promotion { get; set; }

        /// <summary>
        /// 单笔优惠上线  默认是循环  直到上限
        /// </summary>
        public double PromotionLimit { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 无参构造函数
        /// </summary>
        public MemberRule()
        {
            Status = Mc.Mall.Enum.Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            ConditionList = new List<MemberCondition>();
            RuleList=new List<MemberRuleItem>();
        }
    }



}
