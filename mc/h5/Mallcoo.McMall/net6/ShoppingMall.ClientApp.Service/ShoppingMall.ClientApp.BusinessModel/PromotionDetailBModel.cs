using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    public class PromotionDetailList
    {
        public List<PromotionDetailBModel> promotionDetails { get; set; }

        public List<MoneyOffDetailBModel> moneyOffDeatils { get; set; }

        public List<PointsDetailBModel> pointsDetailBModels { get; set; }

        public List<MedalBModel> medalBModels { get; set; }

        public List<MemberBModel> memberBModels { get; set; }

        public PromotionDetailList()
        {

            promotionDetails = new List<PromotionDetailBModel>();

            moneyOffDeatils = new List<MoneyOffDetailBModel>();

            pointsDetailBModels = new List<PointsDetailBModel>();

            medalBModels = new List<MedalBModel>();

            memberBModels = new List<MemberBModel>();
        }
    }
    public class PromotionDetailBModel
    {
        /// <summary>
        /// 券用户投放 券Id
        /// </summary>
        public long CouponID { get; set; }
        /// <summary>
        /// 券中心 券编号
        /// </summary>
        public string CouponCode { get; set; }
        /// <summary>
        /// 券类型
        /// </summary>
        public long CouponType { get; set; }

        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal DiscountPrice { get; set; }

        /// <summary>
        /// 优惠折扣 如8折优惠券 该值为0.2
        /// </summary>
        public decimal Discount { get; set; }

        /// <summary>
        /// 可以使用这张券的产品集合
        /// </summary>
        public List<string> SkuIdList { get; set; }

        /// <summary>
        /// 商户id集合
        /// </summary>
        public List<long> ShopIds { get; set; }

        /// <summary>
        /// 券中心VCode
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 当前计算的位置
        /// </summary>
        public int Index { get; set; }
        /// <summary>
        /// 当前计算累计金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 核销类型
        /// </summary>
        public CouponVerificationType VerificationType { get; set; }

        /// <summary>
        /// 集团券编号
        /// </summary>
        public string GroupCouponCode { get; set; }

        /// <summary>
        /// 券类别
        /// </summary>
        public CouponCategoryEnum CouponCategory { get; set; }
    }



    public class MoneyOffDetailBModel
    {
        public long MoneyOffID { get; set; }
        /// <summary>
        /// 满减类别 满额立减 | 1,满件立减 | 2
        /// </summary>
        public int MoneyOffType { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal DiscountPrice { get; set; }

        /// <summary>
        /// 理论优惠金额
        /// </summary>
        public decimal TheoryPrice { get; set; }

        public List<long> ShopIDList { get; set; }
        public List<string> PropertyValueIdList { get; set; }
        /// <summary>
        /// 优惠的规则 json {"DiscountRuleType":,"DiscountType":,"SatisfyAmount":,"Discount":,}
        /// </summary>
        public string DiscountRuleJsonStr { get; set; }

        /// 当前计算的位置
        /// </summary>
        public int Index { get; set; }
        /// <summary>
        /// 当前计算累计金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 商户预算
        /// </summary>
        public List<MoneyOffBudgetDetailBModel> BudgetList { get; set; }
    }

    /// <summary>
    /// 商户预算
    /// </summary>
    public class MoneyOffBudgetDetailBModel
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 关联 MoneyOffDiscount对象 UniqueCode字段
        /// </summary>
        public string DiscountItemID { get; set; }

        /// <summary>
        /// 剩余预算(单位:分)
        /// </summary>
        public long RemainBudget { get; set; }
    }

    public class PointsDetailBModel
    {
        public List<string> PropertyValueIdList { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal DiscountPrice { get; set; }
        /// <summary>
        /// 优惠积分
        /// </summary>
        public decimal DiscountPoint { get; set; }
    }


    public class MedalBModel
    {
        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal DiscountPrice { get; set; }

        /// <summary>
        /// 可以使用产品集合
        /// </summary>
        public List<string> SkuIdList { get; set; }

        /// <summary>
        /// 商户id集合
        /// </summary>
        public List<long> ShopIdList { get; set; }


        /// <summary>
        /// 参与的勋章Id集合
        /// </summary>
        public List<MedalDto> Medals { get; set; }

        /// <summary>
        /// 活动Id
        /// </summary>
        public long ActivityId { get; set; }

        /// <summary>
        /// 优惠的规则 json 字符串
        /// </summary>
        public string RuleStr { get; set; }

        /// 当前计算的位置
        /// </summary>
        public int Index { get; set; }
        /// <summary>
        /// 当前计算累计金额
        /// </summary>
        public decimal Amount { get; set; }

        public MedalBModel()
        {
            Medals = new List<MedalDto>();
        }
    }

    public class MedalDto
    {

        /// <summary>
        /// 规则类型
        /// </summary>
        public MedalRuleType RuleType { get; set; }

        /// <summary>
        /// 勋章Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 勋章名称
        /// </summary>
        public string Name { get; set; }
    }

    /// <summary>
    /// 满减活动
    /// </summary>
    public class MoneyOffBudgetDeatilBModel
    {
        /// <summary>
        /// 满减活动
        /// </summary>
        public long MoneyOffID { get; set; }
        /// <summary>
        /// 满减类别 满额立减 | 1,满件立减 | 2
        /// </summary>
        public int MoneyOffType { get; set; }

        /// <summary>
        /// 实际优惠金额
        /// </summary>
        public decimal DiscountPrice { get; set; }

        /// <summary>
        /// 实际优惠金额
        /// </summary>
        public decimal TheoryDiscountPrice { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public List<long> ShopIDList { get; set; }
        /// <summary>
        /// skuID
        /// </summary>
        public List<string> PropertyValueIdList { get; set; }
        /// <summary>
        /// 优惠的规则 json {"DiscountRuleType":,"DiscountType":,"SatisfyAmount":,"Discount":,}
        /// </summary>
        public string DiscountRuleJsonStr { get; set; }

        /// <summary>
        /// 预算ID
        /// </summary>
        public long BudgetID { get; set; }

        #region 计算使用

        ///<summary>
        /// 当前计算的位置 
        /// </summary>
        public int Index { get; set; }
        /// <summary>
        /// 当前实际计算累计金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 当前理论计算累计金额
        /// </summary>
        public decimal TheoryAmount { get; set; }
        #endregion



    }

    /// <summary>
    /// 会员权益优惠
    /// </summary>
    public class MemberBModel {
        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal DiscountPrice { get; set; }


        /// <summary>
        /// 实际优惠金额
        /// </summary>
        public decimal TheoryDiscountPrice { get; set; }

        /// <summary>
        /// 可以使用产品集合
        /// </summary>
        public List<string> SkuIdList { get; set; }

        /// <summary>
        /// 商户id集合
        /// </summary>
        public List<long> ShopIdList { get; set; }


        /// <summary>
        /// 参与的会员等级集合
        /// </summary>
        public List<MemberDto> Members { get; set; }

        /// <summary>
        /// 活动Id
        /// </summary>
        public long ActivityId { get; set; }

        /// <summary>
        /// 是否使用预算
        /// </summary>
        public bool OpenBudget { get; set; }

        /// <summary>
        /// 优惠的规则 json 字符串
        /// </summary>
        public string RuleStr { get; set; }

        /// <summary>
        /// 叠加规则
        /// </summary>
        public List<PromotionCatetory> FoldPromotionList { get; set; }


        #region 计算使用字段

        /// <summary>
        /// 当前计算的位置
        /// </summary>
        public int Index { get; set; }
        /// <summary>
        /// 当前计算累计金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 理论优惠金额
        /// </summary>
        public decimal TheoryAmount { get; set; }

        #endregion

    }

    public class MemberDto
    {

        /// <summary>
        /// 规则类型
        /// </summary>
        public MedalRuleType RuleType { get; set; }

        /// <summary>
        /// 会员卡级Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 会员卡级名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 是否为付费会员
        /// </summary>
        public bool IsPro { get; set; }
    }
}
