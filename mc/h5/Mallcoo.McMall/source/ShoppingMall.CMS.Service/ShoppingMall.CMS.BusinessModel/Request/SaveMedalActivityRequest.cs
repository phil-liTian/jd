using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 勋章活动 保存
    /// </summary>
    public class SaveMedalActivityRequest
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public MemberActivityType ActivityType { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime BeginTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime EndTime { get; set; }


        /// <summary>
        /// 参与类型 1 商品 2 商户
        /// </summary>
        public MedalJoinType JoinType { get; set; }


        /// <summary>
        /// 规则类型
        /// </summary>
        public MedalRuleType RuleType { get; set; }

        /// <summary>
        /// 参与商户或商品集合
        /// </summary>
        public List<MedalJoinDto> JoinItems { get; set; }

        /// <summary>
        /// 规则列表
        /// </summary>
        public List<MemberRuleDto> Rules { get; set; }
    }

    /// <summary>
    ///  参与商户或商品集合
    /// </summary>
    public class MedalJoinDto
    {
        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductId { get; set; }

        /// <summary>
        /// 商品SkuId
        /// </summary>
        public string SkuId { get; set; }
    }

    /// <summary>
    /// 规则列表
    /// </summary>
    public class MemberRuleDto
    {

        /// <summary>
        /// 规则Id
        /// </summary>
        public long RuleId { get; set; }

        /// <summary>
        /// 勋章列表
        /// </summary>
        public List<ConditionDto> ConditionList { get; set; }

        /// <summary>
        /// 满足条件 满多少
        /// </summary>
        public double ConditionPrice { get; set; }


        /// <summary>
        /// 优惠类型 1 金额  2 折扣
        /// </summary>
        public MedalPromotionType PromotionType { get; set; }


        /// <summary>
        /// 优惠/打折 
        /// </summary>
        public double Promotion { get; set; }

        /// <summary>
        /// 单笔优惠上限
        /// </summary>
        public double PromotionLimit { get; set; }
    }

    /// <summary>
    /// 限制条件
    /// </summary>
    public class ConditionDto
    {
        /// <summary>
        /// 勋章Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 勋章名称
        /// </summary>
        public string Name { get; set; }
    }
}
