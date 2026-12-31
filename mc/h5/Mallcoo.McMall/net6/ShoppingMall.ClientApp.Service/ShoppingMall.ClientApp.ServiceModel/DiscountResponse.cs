using Raven.Rpc.IContractModel;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 优惠 入参扩展对象
    /// </summary>
    public class ExtendIn
    {
        public List<ExtendIn_Items> ExtendIn_Items { get; set; }

        /// <summary>
        /// 优惠券与满减是否支持叠加 true表示支持
        /// </summary>
        public bool CouponAndMoneyOff { get; set; }
    }

    public class DiscountIn
    {
        public List<DiscountIn_Items> DiscountList { get; set; }
    }

    /// <summary>
    /// 商品信息集合
    /// </summary>
    public class ExtendIn_Items
    {
        public long ShopID { get; set; }
        public string PropertyValueIds { get; set; }
        public int BuyCount { get; set; }
        /// <summary>
        /// 需支付金额
        /// </summary>
        public decimal Price { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public decimal Points { get; set; }

        /// <summary>
        /// 销售价
        /// </summary>
        public decimal SumPrice { get; set; }
        /// <summary>
        /// 活动ID 此处暂时是秒杀活动ID
        /// </summary>
        public long RefID { get; set; }
        /// <summary>
        /// 优惠核心组件 选择的RightsID  积分抵扣需要
        /// </summary>
        public string RightsID { get; set; }



        /// <summary>
        /// 总金额
        /// </summary>
        private decimal _Amount { get; set; }

        /// <summary>
        /// 总金额
        /// </summary>
        public decimal Amount
        {
            get
            {
                if (IsSet)
                {
                    return _Amount;
                }
                return this.Price * this.BuyCount;
            }
            set
            {
                this.IsSet = true;
                _Amount = value;
            }
        }


        /// <summary>
        /// amount 是否已赋值
        /// </summary>
        public bool IsSet { get; set; } = false;
    }


    /// <summary>
    /// 优惠计算返回对象，主要用于优惠叠加场景
    /// </summary>
    public class ExtendOutModel
    {

        public List<ExtendOut> ExtendOuts { get; set; }

        /// <summary>
        /// 输入值
        /// </summary>
        public string ExtendIn { get; set; }

    }

    /// <summary>
    /// 优惠 出参扩展对象
    /// </summary>
    public class ExtendOut
    {
        public List<ExtendOut_Coupons> ExtendOut_Coupons { get; set; }

        public List<ExtendOut_MoneyOff> ExtendOut_MoneyOffItems { get; set; }

        public List<ExtendOut_Points> ExtendOut_PointsItems { get; set; }

        public List<ExtendOut_Medal> ExtendOut_MedalItems { get; set; }

        public List<ExtendOut_Member> ExtendOut_Members { get; set; }
    }

    /// <summary>
    /// 券信息集合
    /// </summary>
    public class ExtendOut_Coupons
    {
        public long CouponID { get; set; }
        public string RuleNo { get; set; }
        public string VCode { get; set; }
        /// <summary>
        /// 券类型
        /// </summary>
        public int CouponType { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 优惠折扣
        /// </summary>
        public decimal Discount { get; set; }

        public List<long> ShopIDList { get; set; }
        public List<string> PropertyValueIdList { get; set; }

        /// <summary>
        /// 券核销类型
        /// </summary>
        public Enum.CouponVerificationType VerificationType { get; set; }

        /// <summary>
        /// 集团券编号
        /// </summary>
        public string GroupRuleNo { get; set; }

        /// <summary>
        /// 券种类
        /// </summary>
        public int CouponCategory { get; set; }
    }

    /// <summary>
    /// 满减信息集合
    /// </summary>
    public class ExtendOut_MoneyOff
    {
        public long MoneyOffID { get; set; }

        /// <summary>
        /// 满减类别 满额立减 | 1,满件立减 | 2
        /// </summary>
        public int MoneyOffType { get; set; }

        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 理论优惠金额
        /// </summary>
        public decimal TheoryAmount { get; set; }
        public List<long> ShopIDList { get; set; }
        public List<string> PropertyValueIdList { get; set; }
        /// <summary>
        /// 优惠的规则 json {"DiscountRuleType":,"DiscountType":,"SatisfyAmount":,"Discount":,}
        /// </summary>
        public string DiscountRule { get; set; }

        /// <summary>
        /// 商户预算
        /// </summary>
        public List<ExtendOut_MoneyOffBudget> BudgetList { get; set; }

    }

    /// <summary>
    /// 商户预算
    /// </summary>
    public class ExtendOut_MoneyOffBudget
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

    /// <summary>
    /// 积分抵扣信息集合
    /// </summary>
    public class ExtendOut_Points
    {
        /// <summary>
        /// 使用积分
        /// </summary>
        public decimal Points { get; set; }

        /// <summary>
        /// 需要的额外的金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        ///商品PropertyValueId
        /// </summary>
        public string PropertyValueIds { get; set; }
    }

    /// <summary>
    /// 勋章优惠信息集合
    /// </summary>
    public class ExtendOut_Medal
    {
        /// <summary>
        /// 活动Id
        /// </summary>
        public long ActivityId { get; set; }
        /// <summary>
        /// 勋章信息 集合
        /// </summary>
        public List<ExtendOut_MedalItem> MedalDtos;
        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 参与的商户
        /// </summary>
        public List<long> ShopIdList { get; set; }

        /// <summary>
        /// 参与的商品
        /// </summary>
        public List<string> SkuIdList { get; set; }

        /// <summary>
        /// 优惠的规则 json 字符串
        /// </summary>
        public string RuleStr { get; set; }
        public ExtendOut_Medal()
        {
            MedalDtos = new List<ExtendOut_MedalItem>();
        }
    }

    public class ExtendOut_MedalItem
    {
        /// <summary>
        /// 规则类型
        /// </summary>
        public MedalRuleType RuleType { get; set; }
        /// <summary>
        /// 勋章Id
        /// </summary>
        public long MedalID { get; set; }

        /// <summary>
        /// 勋章名称
        /// </summary>
        public string MedalName { get; set; }
    }



    /// <summary>
    /// 会员优惠信息集合
    /// </summary>
    public class ExtendOut_Member
    {
        /// <summary>
        /// 活动Id
        /// </summary>
        public long ActivityId { get; set; }

        /// <summary>
        /// 是否使用预算
        /// </summary>
        public bool OpenBudget { get; set; }

        /// <summary>
        /// 会员信息 集合
        /// </summary>
        public List<ExtendOut_MemebrItem> MemberDtos;
        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal Amount { get; set; }


        /// <summary>
        /// 理论优惠金额
        /// </summary>
        public decimal TheoryAmount { get; set; }

        /// <summary>
        /// 参与的商户
        /// </summary>
        public List<long> ShopIdList { get; set; }

        /// <summary>
        /// 参与的商品
        /// </summary>
        public List<string> SkuIdList { get; set; }

        /// <summary>
        /// 优惠的规则 json 字符串
        /// </summary>
        public string RuleStr { get; set; }

        /// <summary>
        /// 叠加规则
        /// </summary>
        public List<PromotionCatetory> FoldPromotionList { get; set; }

        public ExtendOut_Member()
        {
            MemberDtos = new List<ExtendOut_MemebrItem>();
        }
    }

    public class ExtendOut_MemebrItem
    {
        /// <summary>
        /// 规则类型
        /// </summary>
        public MedalRuleType RuleType { get; set; }
        /// <summary>
        /// 会员等级Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 会员等级名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 是否为付费会员
        /// </summary>
        public bool IsPro { get; set; }
    }

    public class ExtendOut_MoneyOff_DiscountRule
    {
        /// <summary>
        /// 优惠规则类别。当该字段值为2时，优惠规则列表只有一条数据。
        /// </summary>
        public int DiscountRuleType { get; set; }

        /// <summary>
        /// 满N元减：满 XX 元（单位：元，最多两位小数）
        /// 满N件减：满 XX 件（单位：件，一定是正整数）
        /// </summary>
        public decimal SatisfyAmount { get; set; }

        /// <summary>
        /// 优惠类别
        /// </summary>
        public int DiscountType { get; set; }

        /// <summary>
        /// DiscountType为优惠金额 则为订单优惠金额（单位：元，最多两位小数）
        /// DiscountType为优惠打折 则为订单折扣率（比如 8折 在此处表现就是 0.8）(最多两位小数)
        /// </summary>
        public decimal Discount { get; set; }
        /// <summary>
        /// 唯一标识
        /// </summary>
        public string UniqueCode { get; set; }
    }



    public class DiscountIn_Items
    {
        public int OrderRecord { get; set; }

        public string RightsID { get; set; }
    }

    /// <summary>
    ///勋章优惠 返回
    /// </summary>
    public class MedalIn_RightID
    {

        /// <summary>
        /// 活动Id
        /// </summary>
        public long ActivityId { get; set; }
        /// <summary>
        /// 勋章Id 集合
        /// </summary>
        public List<long> MedalIds { get; set; }

    }

}
