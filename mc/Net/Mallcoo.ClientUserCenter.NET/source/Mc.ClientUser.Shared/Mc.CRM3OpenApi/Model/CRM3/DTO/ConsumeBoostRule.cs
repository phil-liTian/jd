using System;
using System.Collections.Generic;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 查询用户命中消费积分规则 请求
    /// </summary>
    public class GetConsumeBoostRuleRequest : BaseRequest
    {
        public long projectId { get; set; }
        public long userId { get; set; }
        public string userRefId { get; set; }
        public long shopId { get; set; }
        public string shopCode { get; set; }
        public long commercialTypeId { get; set; }
    }

    /// <summary>
    /// 查询用户命中消费积分规则 响应 Data
    /// </summary>
    public class GetConsumeBoostRuleDTO
    {
        public long ruleId { get; set; }
        public string ruleName { get; set; }
        public int ruleLevel { get; set; }
        public int isSimpleRuleMode { get; set; }
        public int computingMode { get; set; }
        public DateTime effectiveTime { get; set; }

        public long memberCardConfigId { get; set; }
        public string memberCardTitle { get; set; }
        public int memberCardLevel { get; set; }
        public decimal multiple { get; set; }

        public List<ConsumeBoostRuleItemDTO> ruleItemList { get; set; }
        public List<ConsumeBoostMccRuleDTO> mccRuleList { get; set; }
        public List<ConsumeBoostShopInfoDTO> shopList { get; set; }
        public List<ConsumeBoostCategoryInfoDTO> categoryList { get; set; }
        public string description { get; set; }
    }

    /// <summary>
    /// 批量查询用户命中消费积分规则 请求
    /// </summary>
    public class GetConsumeBoostRuleBatchRequest : BaseRequest
    {
        public long projectId { get; set; }
        public string userRefId { get; set; }
        public List<long> shopIdList { get; set; }
    }

    /// <summary>
    /// 批量查询用户命中消费积分规则 响应 Data
    /// </summary>
    public class GetConsumeBoostRuleBatchDTO : GetConsumeBoostRuleDTO
    {
        public long shopId { get; set; }
    }

    public class ConsumeBoostRuleItemDTO
    {
        public decimal beginTotalAmount { get; set; }
        public decimal endTotalAmount { get; set; }
        public decimal unit { get; set; }
        public decimal bonus { get; set; }
    }

    public class ConsumeBoostMccRuleDTO
    {
        public long mccId { get; set; }
        public string mccTitle { get; set; }
        public decimal multiple { get; set; }
    }

    public class ConsumeBoostShopInfoDTO
    {
        public long shopId { get; set; }
        public string shopName { get; set; }
        public string shopCode { get; set; }
    }

    public class ConsumeBoostCategoryInfoDTO
    {
        public long categoryId { get; set; }
        public string categoryName { get; set; }
    }

    /// <summary>
    /// 商户消费积分规则查询 请求
    /// </summary>
    public class GetShopConsumeBoostRuleRequest : BaseRequest
    {
        public long projectId { get; set; }
        public List<long> shopIdList { get; set; }
    }

    /// <summary>
    /// 商户消费积分规则查询 响应 Data
    /// </summary>
    public class GetShopConsumeBoostRuleDTO
    {
        public long shopId { get; set; }
        public long ruleId { get; set; }
        public string ruleName { get; set; }
        public int ruleLevel { get; set; }
        public int isSimpleRuleMode { get; set; }
        public int computingMode { get; set; }
        public DateTime effectiveTime { get; set; }
        public List<ConsumeBoostRuleItemDTO> ruleItemList { get; set; }
        public List<ShopConsumeMccRuleDTO> mccRuleList { get; set; }
        public List<long> shopList { get; set; }
        public List<long> categoryList { get; set; }
        public List<ShopConsumeCategoryDoubleDTO> categoryDoubleList { get; set; }
        public string description { get; set; }
    }

    public class ShopConsumeMccRuleDTO
    {
        public long mccId { get; set; }
        public decimal multiple { get; set; }
    }

    public class ShopConsumeCategoryDoubleDTO
    {
        public long categoryId { get; set; }
        public List<long> subCategoryIdList { get; set; }
    }
}
