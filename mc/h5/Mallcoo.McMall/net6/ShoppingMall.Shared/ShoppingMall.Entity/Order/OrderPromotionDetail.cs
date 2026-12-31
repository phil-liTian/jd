using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 订单优惠明细
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderPromotionDetail : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopID { get; set; }


        /// <summary>
        ///原订单ID
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 退款表ID
        /// </summary>
        public long ReturnOrderID { get; set; }
        /// <summary>
        /// 订单详情Id
        /// </summary>
        public long OrderDetailId { get; set; }
        /// <summary>
        /// 商品属性值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }
        /// <summary>
        /// 优惠明细类型 1 下单 2 退单
        /// </summary>
        public OrderPromotionDetailType Type { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单明细标识
        /// </summary>
        public string OrderDetailNbr { get; set; }


        #region 商品积分金额换算比率
        /// <summary>
        /// 商品积分金额换算比率（金额）
        /// </summary>
        public decimal ProductMoney { get; set; }
        /// <summary>
        /// 商品积分金额换算比率（积分）
        /// </summary>
        public decimal ProductBonus { get; set; }
        #endregion

        /// <summary>
        /// 优惠明细
        /// </summary>
        public List<PromotionItem> PromotionItems { get; set; }

        /// <summary>
        /// 若是订单则为订单支付成功订单 若是退单 则是退款成功订单
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? OrderTime { get; set; }

        #region other

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }


        /// <summary>
        /// 更新者ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 更新者姓名
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }


        #endregion

        /// <summary>
        /// 
        /// </summary>
        public OrderPromotionDetail()
        {
            PromotionItems = new List<PromotionItem>();
            CreateTime = DateTime.Now;
            UpdateTime=DateTime.Now;

        }
    }

    /// <summary>
    /// 商品优惠明细
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PromotionItem
    {
        /// <summary>
        /// 券Id
        /// </summary>
        public long CouponID { get; set; }
        /// <summary>
        /// 券类型
        /// </summary>
        public PromotionType Type { get; set; }

        /// <summary>
        /// 原始优惠金额
        /// </summary>
        public decimal PromotionPrice { get; set; }

        /// <summary>
        /// 是否开启预算配置
        /// </summary>
        public bool OpenBudget { get; set; }

        /// <summary>
        /// 计算优惠金额(满减预算)
        /// </summary>
        public decimal TheoryPromotionPrice { get; set; }

        /// <summary>
        /// 原始优惠积分
        /// </summary>
        public decimal PromotionPoints { get; set; }

        /// <summary>
        /// 退款过后的优惠金额 PromotionPrice-BackPromotionPrice
        /// </summary>
        public decimal SubPromotionPrice { get; set; }
        /// <summary>
        /// 退款过后的优惠积分 PromotionPoints-BackPromotionPoints
        /// </summary>
        public decimal SubPromotionPoints { get; set; }

        /// <summary>
        /// 退还优惠金额;
        /// </summary>
        public decimal BackPromotionPrice { get; set; }

        /// <summary>
        /// 退还兑换积分
        /// </summary>
        public decimal BackPromotionPoints { get; set; }

        /// <summary>
        /// 券模板编号
        /// </summary>
        public string CouponCode { get; set; }

        /// <summary>
        /// 集团券模板编号
        /// </summary>
        public string GroupCouponCode { get; set; }

        /// <summary>
        /// 活动Id 券优惠的时为券活动Id,秒杀时为秒杀活动Id
        /// </summary>
        public long RefId { get; set; }

        /// <summary>
        /// 活动活动子项Id
        /// </summary>
        public long RefItemId { get; set; }

        /// <summary>
        /// 商户集合
        /// </summary>
        public List<long> ShopIds { get; set; }

        /// <summary>
        /// 券VCode
        /// </summary>
        public string VCode { get; set; }

        #region 优惠规则内容
        /// <summary>
        /// json字符串 表示优惠规则内容 如满减的DiscountRule
        /// </summary>
        public string JsonStr { get; set; }

        /// <summary>
        /// 勋章
        /// </summary>
        public MedalEntity MedalEntity { get; set; }

        /// <summary>
        /// 会员优惠
        /// </summary>
        public MemberEntity MemberEntity { get; set; }
        #endregion

        #region 补差金额

        /// <summary>
        /// 补差活动ID
        /// </summary>
        public long SCID { get; set; }

        /// <summary>
        /// 补差比例
        /// </summary>
        public double SCRate { get; set; }

        /// <summary>
        /// 原补差金额[商场]， 生成后始终不会变
        /// </summary>
        public decimal SCAmount { get; set; }

        /// <summary>
        /// 退款后的补差金额=SCAmount-BackSCAmount
        /// </summary>
        public decimal SubSCAmount { get; set; }

        /// <summary>
        /// 退还的补偿金额
        /// </summary>
        public decimal BackSCAmount { get; set; }

        #endregion

        /// <summary>
        /// 积分金额比例（金额）
        /// </summary>
        public decimal RateMoney { get; set; }

        /// <summary>
        /// 积分金额比例（积分）
        /// </summary>
        public decimal RatePoints { get; set; }

        /// <summary>
        /// 用户会员卡等级
        /// </summary>
        public string CardLevel { get; set; }

        /// <summary>
        /// 付费会员卡等级
        /// </summary>
        public string PlusCardLevel { get; set; }

        /// <summary>
        /// 定制专项（批量下单），已定制订单 产生的优惠金额
        /// </summary>
        public decimal CustomPromotion { get; set; }

        /// <summary>
        /// 定制专项（批量下单），已定制订单 产生的优惠积分
        /// </summary>
        public decimal CustomPoints { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public PromotionItem()
        {
            MedalEntity = new MedalEntity();
        }
    }

    /// <summary>
    /// 勋章优惠相关勋章信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MedalList
    {
        /// <summary>
        /// 勋章Id
        /// </summary>
        public long MedalId { get; set; }

        /// <summary>
        /// 勋章名称
        /// </summary>
        public string MedalName { get; set; }
    }

    /// <summary>
    /// 勋章相关信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MedalEntity
    {

        /// <summary>
        /// 是否是勋章专享
        /// </summary>
        public MedalRuleType RuleType { get; set; }

        /// <summary>
        /// 用户符合勋章
        /// </summary>
        public List<MedalList> Medals { get; set; }

        public MedalEntity()
        {
            Medals = new List<MedalList>();
        }
    }

    [BsonIgnoreExtraElements]
    public class MemberEntity {

        /// <summary>
        /// 是否是勋章专享
        /// </summary>
        public MedalRuleType RuleType { get; set; }

        /// <summary>
        /// 叠加规则
        /// </summary>
        public List<PromotionCatetory> FoldPromotionList { get; set; }

        public List<MemberList> Members { get; set; }

        public MemberEntity()
        {
            Members = new List<MemberList>();
        }
    }

    /// <summary>
    /// 勋章优惠相关勋章信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberList
    {
        /// <summary>
        /// 会员等级Id
        /// </summary>
        public long CardID { get; set; }

        /// <summary>
        /// 会员等级名称
        /// </summary>
        public string CardName { get; set; }

        /// <summary>
        /// 是否为付费会员
        /// </summary>
        public bool IsPro { get; set; }
    }

}
