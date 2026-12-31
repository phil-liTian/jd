using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 勋章活动Dto
    /// </summary>
    public class MedalDto
    {
        /// <summary>
        /// 活动Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public MemberActivityType ActivityType { get; set; }


        /// <summary>
        /// 优惠叠加配置
        /// </summary>
        public List<PromotionFlodType> FoldConfigList { get; set; }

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
        /// 规则列表
        /// </summary>
        public List<MemberRuleDto> RuleDtos { get; set; }

        /// <summary>
        /// 参与商户或商品集合
        /// </summary>
        public List<JoinItemDto> ItemDtos { get; set; }

        /// <summary>
        /// 是否开启预算
        /// </summary>
        public bool OpenBudget { get; set; }

        /// <summary>
        /// 总预算(单位:分)
        /// </summary>
        public long TotalBudget { get; set; }

        /// <summary>
        /// 剩余预算（单位：分），当商户没有分配预算时使用该字段
        /// </summary>
        public long RemainBudget { get; set; }

        /// <summary>
        /// 活动预算说明
        /// </summary>
        public string BudgetDesc { get; set; }

        public MedalDto() {
            RuleDtos = new List<MemberRuleDto>();
            ItemDtos = new List<JoinItemDto>();
        }
    }

    /// <summary>
    ///  参与商户或商品
    /// </summary>
    public class JoinItemDto {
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


        /// <summary>
        /// 商品名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        public string ProductCode { get; set; }

        /// <summary>
        /// 商品sku名称
        /// </summary>
        public string SkuName { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public long Store { get; set; }

        /// <summary>
        /// 销售价
        /// </summary>
        public decimal SumPrice { get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public string Url { get; set; }
    }
}
