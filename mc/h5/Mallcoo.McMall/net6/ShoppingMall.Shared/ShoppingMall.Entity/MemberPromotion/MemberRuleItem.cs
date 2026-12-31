using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.MemberPromotion
{

    /// <summary>
    /// 会员权益活动子集
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberRuleItem
    {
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
    }
}
