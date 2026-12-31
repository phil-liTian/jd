using Mallcoo.Lib.Enum;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 满减活动创建
    /// </summary>
    public class SaveMoneyOffRequest
    {
        /// <summary>
        /// 活动Id
        /// </summary>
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
        /// 优惠集合
        /// </summary>
        public List<MoneyOffDiscountDto> MoneyOffDiscountList { get; set; }

        /// <summary>
        /// 是否开启预算
        /// </summary>
        public bool OpenBudget { get; set; }

        /// <summary>
        /// 总预算(单位:元)
        /// </summary>
        public decimal TotalBudget { get; set; }

        /// <summary>
        /// 剩余预算（单位：分），当商户没有分配预算时使用该字段
        /// </summary>
        public long RemainBudget { get; set; }

        /// <summary>
        /// 活动预算说明
        /// </summary>
        public string BudgetDesc { get; set; }
    }

    /// <summary>
    /// 活动规则
    /// </summary>
    public class MoneyOffDiscountDto {
        /// <summary>
        /// 唯一标识
        /// </summary>
        public string UniqueCode { get; set; }

        /// <summary>
        /// 参与方式 默认按照商户
        /// </summary>
        public MoneyOffJoinMode JoinMode { get; set; }

        /// <summary>
        /// 是否全部商户参与（true：全部商户，false：手动选择商户）
        /// </summary>
        [Obsolete("满减二期更新，对应到 JoinType字段")]
        public bool IsAllShop { get; set; }

        /// <summary>
        /// 参与类型
        /// </summary>
        public MoneyOffJoinType JoinType { get; set; }

        /// <summary>
        /// 参与商户集合（当选择全部商户参与时（IsAllShop），此列无值）
        /// </summary>
        [Obsolete("满减二期更新，对应到 Items")]
        public List<Entity.JoinShop> JoinShopList { get; set; }

        /// <summary>
        /// 选择的商户或者商品集合 如果参与类型为所有商户 则为空
        /// </summary>
        public List<MoneyOffDiscountItem> Items { get; set; }

        /// <summary>
        /// 优惠规则类别。当该字段值为2时，优惠规则列表只有一条数据。
        /// </summary>
        public DiscountRuleType DiscountRuleType { get; set; }

        /// <summary>
        /// 优惠的规则列表
        /// 注：第几条数据就是几级优惠（例：DiscountRuleList[1] = 二级优惠）
        /// </summary>
        public List<DiscountRule> DiscountRuleList { get; set; }
      
        /// <summary>
        /// 单商户预算
        /// </summary>
        public List<MoneyOffBudgetDto> BudgetList { get; set; }
    }

    /// <summary>
    /// 单商户预算
    /// </summary>
    public class MoneyOffBudgetDto {
        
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
        public decimal? TotalBudget { get; set; }
    }
}
