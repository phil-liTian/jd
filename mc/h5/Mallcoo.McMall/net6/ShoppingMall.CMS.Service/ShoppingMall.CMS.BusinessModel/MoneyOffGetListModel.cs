using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 获取满减/满拆活动详情
    /// </summary>
    public class MoneyOffGetListModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 活动有效期【开始时间】
        /// </summary>
        public DateTime BeginTime { get; set; }

        /// <summary>
        /// 活动有效期【结束时间】
        /// </summary>
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 满减类别
        /// </summary>
        public MoneyOffType MoneyOffType { get; set; }

        /// <summary>
        /// 是否上线： true|已上线，false|已下线
        /// </summary>
        public bool IsOnline { get; set; }

        /// <summary>
        /// 是否开启预算
        /// </summary>
        public bool OpenBudget { get; set; }

        /// <summary>
        /// 总预算(单位:分)
        /// </summary>
        public long TotalBudget { get; set; }

        /// <summary>
        /// 商户剩余预算
        /// </summary>
        public long ShopRemainBudget { get; set; }

        /// <summary>
        /// 剩余预算（单位：分），当商户没有分配预算时使用该字段
        /// </summary>
        public long RemainBudget { get; set; }

        /// <summary>
        /// 活动预算说明
        /// </summary>
        public string BudgetDesc { get; set; }

        /// <summary>
        /// 优惠集合
        /// </summary>
        public List<MoneyOffDiscountModel> MoneyOffDiscountList { get; set; }
    }

    public class MoneyOffDiscountModel
    {

        /// <summary>
        /// 唯一标识
        /// </summary>
        public string UniqueCode { get; set; }

        /// <summary>
        /// 参与方式 默认按照商户
        /// </summary>
        public MoneyOffJoinMode JoinMode { get; set; }


        /// <summary>
        /// 是否跨店满减
        /// </summary>
        public bool IsCrossShop { get; set; }

        /// <summary>
        /// 参与类型
        /// </summary>
        public MoneyOffJoinType JoinType { get; set; }

        /// <summary>
        /// 选择的商户或者商品集合 如果参与类型为所有商户 则为空
        /// </summary>
        public List<MoneyOffDiscountItemModel> Items { get; set; }

        /// <summary>
        /// 优惠规则类别。当该字段值为2时，优惠规则列表只有一条数据。
        /// </summary>
        public DiscountRuleType DiscountRuleType { get; set; }

        /// <summary>
        /// 优惠的规则列表
        /// 注：第几条数据就是几级优惠（例：DiscountRuleList[1] = 二级优惠）
        /// </summary>
        public List<DiscountRuleModel> DiscountRuleList { get; set; }

        /// <summary>
        /// 商户预算
        /// </summary>
        public List<MoneyOffBudgetModel> MoneyOffBudgetList { get; set; }
    }

    public class MoneyOffDiscountItemModel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商品ID 如为按商户则为0
        /// </summary>
        public long ProductId { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }
        /// <summary>
        /// 商品编号
        /// </summary>
        public string ProductCode { get; set; }

        /// <summary>
        /// 规格名称
        /// </summary>
        public string PropertyValueNames { get; set; }
        /// <summary>
        /// 商品 SkuId 如为按商户则为0
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 规格库存
        /// </summary>
        public long StoreCount { get; set; }


        /// <summary>
        /// 规格销售价
        /// </summary>
        public decimal SumPrice { get; set; }
        /// <summary>
        /// 商品图片完整url
        /// </summary>
        public string PhotoFullUrl { get; set; }
    }

    public class DiscountRuleModel
    {
        /// <summary>
        /// 满N元减：满 XX 元（单位：元，最多两位小数）
        /// 满N件减：满 XX 件（单位：件，一定是正整数）
        /// </summary>
        public decimal SatisfyAmount { get; set; }

        /// <summary>
        /// 优惠类别
        /// </summary>
        public DiscountType DiscountType { get; set; }

        /// <summary>
        /// DiscountType为优惠金额 则为订单优惠金额（单位：元，最多两位小数）
        /// DiscountType为优惠打折 则为订单折扣率（比如 8折 在此处表现就是 0.8）(最多两位小数)
        /// </summary>
        public decimal Discount { get; set; }

        /// <summary>
        /// 单笔订单使用上线 只针对循环满减 为空表示不限 并且必须大于等于折扣金额
        /// </summary>
        public decimal? LimitAmount { get; set; }

    }

    /// <summary>
    /// 商户预算
    /// </summary>
    public class MoneyOffBudgetModel {
        /// <summary>
        /// 
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 满减活动Id
        /// </summary>
        public long MoneyOffID { get; set; }

        /// <summary>
        /// 关联 MoneyOffDiscount对象 UniqueCode字段
        /// </summary>
        public string DiscountItemID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 总预算(单位:元) 0 标识无预算不参与活动 如果为null表示使用总的剩余预算
        /// </summary>
        public long TotalBudget { get; set; }


        /// <summary>
        /// 剩余预算(单位:分)
        /// </summary>
        public long RemainBudget { get; set; }
    }
}
