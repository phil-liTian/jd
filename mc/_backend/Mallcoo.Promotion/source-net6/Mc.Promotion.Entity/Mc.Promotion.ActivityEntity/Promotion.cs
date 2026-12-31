using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.ActivityEntity
{
    /// <summary>
    /// 活动-优惠
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class Promotion:Mc.Mall.Entity.Promotion
    {
        /// <summary>
        /// 单日场次限制
        /// </summary>
        public int? DayCycleSessionLimit { get; set; }
        /// <summary>
        /// 单日人次限制
        /// </summary>
        public int? DayCyclePersionLimit { get; set; }
        
        /// <summary>
        /// 是否开启会员优惠价
        /// </summary>
        public bool IsOpenMemberPrice { get; set; }
        
        /// <summary>
        /// 会员优惠价列表
        /// </summary>
        public List<MemberPriceItem> MemberPriceList { get; set; }

        /// <summary>
        /// 活动地址
        /// </summary>
        public string ActAddress { get; set; }

        /// <summary>
        /// 特殊标签列表
        /// </summary>
        public List<SpecialTagItem> SpecialTagList { get; set; }

        /// <summary>
        /// 活动筛选项列表
        /// </summary>
        public List<ActFilterItem> ActFilterList { get; set; }

        /// <summary>
        /// 优惠发放口令（每个优惠仅支持配置一条口令，最多20个字符）
        /// </summary>
        public string GrantCode { get; set; }

    }

    [Serializable]
    [BsonIgnoreExtraElements]
    public class MemberPriceItem
    {
        /// <summary>
        /// 会员ID
        /// </summary>
        public string MemberID { get; set; }
        /// <summary>
        /// 会员名称
        /// </summary>
        public string MemberName { get; set; }
        /// <summary>
        /// 会员类型
        /// </summary>
        public string MemberType { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public int PayType { get; set; }
        /// <summary>
        /// 总金额
        /// </summary>
        public decimal TotalAmount { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal PayAmount { get; set; }
        /// <summary>
        /// 支付积分
        /// </summary>
        public int DeductionBonus { get; set; }
    }

    /// <summary>
    /// 特殊标签项
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class SpecialTagItem
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }
    }

    /// <summary>
    /// 活动筛选项
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ActFilterItem
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }
    }

}
