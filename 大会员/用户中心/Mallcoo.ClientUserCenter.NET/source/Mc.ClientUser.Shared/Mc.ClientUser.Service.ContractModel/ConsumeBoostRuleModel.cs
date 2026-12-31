using System;
using System.Collections.Generic;

namespace Mc.ClientUser.Service.ContractModel
{
    public class GetConsumeBoostRuleRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 商户ID（与 ShopCode 二选一，可不传）
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 第三方商户编号（与 ShopID 二选一，可不传）
        /// </summary>
        public string ShopCode { get; set; }

        /// <summary>
        /// 业态ID（可不传）
        /// </summary>
        public long CommercialTypeId { get; set; }
    }

    public class GetConsumeBoostRuleResponse : ResponseModel<ConsumeBoostRuleModel>
    {
    }

    public class GetConsumeBoostRuleBatchRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 商户ID集合，最多10个
        /// </summary>
        public List<long> ShopIDList { get; set; }
    }

    public class GetConsumeBoostRuleBatchResponse : ResponseModel<List<ConsumeBoostRuleBatchModel>>
    {
    }

    public class ConsumeBoostRuleBatchModel : ConsumeBoostRuleModel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
    }

    public class ConsumeBoostRuleModel
    {
        public long RuleID { get; set; }
        public string RuleName { get; set; }
        /// <summary>
        /// 规则层级：1=商户层，2=业态层，3=全局层
        /// </summary>
        public int RuleLevel { get; set; }
        /// <summary>
        /// 是否简易模式：0=否，1=是
        /// </summary>
        public int IsSimpleRuleMode { get; set; }
        /// <summary>
        /// 积分计算方式
        /// </summary>
        public int ComputingMode { get; set; }
        public DateTime EffectiveTime { get; set; }

        /// <summary>
        /// 命中的会员卡等级 ID
        /// </summary>
        public long MemberCardConfigID { get; set; }
        /// <summary>
        /// 命中的会员卡等级名称
        /// </summary>
        public string MemberCardTitle { get; set; }
        /// <summary>
        /// 命中的会员卡等级数值
        /// </summary>
        public int MemberCardLevel { get; set; }
        /// <summary>
        /// 命中的积分倍率
        /// </summary>
        public decimal Multiple { get; set; }

        /// <summary>
        /// 积分规则明细列表
        /// </summary>
        public List<ConsumeBoostRuleItemModel> RuleItemList { get; set; }
        /// <summary>
        /// 会员卡类型积分倍率列表
        /// </summary>
        public List<ConsumeBoostMccRuleModel> MccRuleList { get; set; }
        /// <summary>
        /// 规则关联商户列表（商户层规则时有值）
        /// </summary>
        public List<ConsumeBoostShopInfoModel> ShopList { get; set; }
        /// <summary>
        /// 规则关联业态列表（业态层规则时有值）
        /// </summary>
        public List<ConsumeBoostCategoryInfoModel> CategoryList { get; set; }

        /// <summary>
        /// 即用型描述文本
        /// </summary>
        public string Description { get; set; }
    }

    public class ConsumeBoostRuleItemModel
    {
        public decimal BeginTotalAmount { get; set; }
        public decimal EndTotalAmount { get; set; }
        public decimal Unit { get; set; }
        public decimal Bonus { get; set; }
    }

    public class ConsumeBoostMccRuleModel
    {
        public long MccId { get; set; }
        public string MccTitle { get; set; }
        public decimal Multiple { get; set; }
    }

    public class ConsumeBoostShopInfoModel
    {
        public long ShopId { get; set; }
        public string ShopName { get; set; }
        public string ShopCode { get; set; }
    }

    public class ConsumeBoostCategoryInfoModel
    {
        public long CategoryId { get; set; }
        public string CategoryName { get; set; }
    }

    public class GetShopConsumeBoostRuleRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID集合，最多10个
        /// </summary>
        public List<long> ShopIDList { get; set; }
    }

    public class GetShopConsumeBoostRuleResponse : ResponseModel<List<ShopConsumeBoostRuleModel>>
    {
    }

    public class ShopConsumeBoostRuleModel
    {
        public long ShopID { get; set; }
        public long RuleID { get; set; }
        public string RuleName { get; set; }
        /// <summary>
        /// 规则层级：1=项目层，2=业态层，3=商户层
        /// </summary>
        public int RuleLevel { get; set; }
        /// <summary>
        /// 是否简易模式：0=否，1=是
        /// </summary>
        public int IsSimpleRuleMode { get; set; }
        /// <summary>
        /// 积分计算方式
        /// </summary>
        public int ComputingMode { get; set; }
        public DateTime EffectiveTime { get; set; }

        /// <summary>
        /// 积分规则明细列表
        /// </summary>
        public List<ConsumeBoostRuleItemModel> RuleItemList { get; set; }
        /// <summary>
        /// 会员卡类型积分倍率列表
        /// </summary>
        public List<ShopConsumeMccRuleModel> MccRuleList { get; set; }
        /// <summary>
        /// 规则关联商户ID列表（商户层规则时有值）
        /// </summary>
        public List<long> ShopList { get; set; }
        /// <summary>
        /// 规则关联业态ID列表（业态层规则时有值）
        /// </summary>
        public List<long> CategoryList { get; set; }
        /// <summary>
        /// 规则关联父业态/子业态组合列表（业态层规则时有值）
        /// </summary>
        public List<ShopConsumeCategoryDoubleModel> CategoryDoubleList { get; set; }

        /// <summary>
        /// 描述文本
        /// </summary>
        public string Description { get; set; }
    }

    public class ShopConsumeMccRuleModel
    {
        public long MccId { get; set; }
        public decimal Multiple { get; set; }
    }

    public class ShopConsumeCategoryDoubleModel
    {
        public long CategoryId { get; set; }
        public List<long> SubCategoryIdList { get; set; }
    }
}
