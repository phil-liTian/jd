using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XC
{
    /// <summary>
    /// SAP营销产品关联券
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MarketingProductRelatedCoupon : LBaseMPEntity
    {
        /// <summary>
        /// 项目主数据编号
        /// </summary>
        public string PrjMainID { get; set; }

        /// <summary>
        /// 营销产品ID
        /// </summary>
        public string ProductID { get; set; }
        /// <summary>
        /// 档期ID
        /// </summary>
        public string SchedulingID { get; set; }
        /// <summary>
        /// 档期
        /// </summary>
        public string Scheduling { get; set; }

        /// <summary>
        /// 产品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 关联券
        /// </summary>
        public RelatedCoupon Coupon { get; set; }

        /// <summary>
        /// 关联券
        /// </summary>
        [BsonIgnore]
        public List<long> RuleIDList { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Mc.Mall.Enum.Status Status { get; set; } = Mc.Mall.Enum.Status.Normal;

        /// <summary>
        /// 券规则ID
        /// </summary>
        public long RuleID { get; set; }

        /// <summary>
        /// 规则编码
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 爆发期列表
        /// </summary>
        public List<string> PeriodList { get; set; }

        /// <summary>
        /// 爆发期
        /// </summary>
        public string Period { get; set; }

        /// <summary>
        /// 是否团购活动
        /// </summary>
        public bool IsGroupOn { get; set; }

        /// <summary>
        /// 团购活动
        /// </summary>
        public GroupOnItem GroupOn { get; set; }

        /// <summary>
        /// 分组ID
        /// </summary>
        public string GroupID { get; set; }
    }

    public class GroupOnItem
    {
        /// <summary>
        /// 团购活动ID
        /// </summary>
        public long GroupOnID { get; set; }

        /// <summary>
        /// 团购活动名称
        /// </summary>
        public string GroupOnName { get; set; }
    }

    /// <summary>
    /// 关联券
    /// </summary>
    [BsonIgnoreExtraElements(true)]
    public class RelatedCoupon
    {
        /// <summary>
        /// 券规则ID
        /// </summary>
        public long RuleID { get; set; }

        /// <summary>
        /// 规则编码
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 核销方
        /// </summary>
        public string Verification { get; set; }

        /// <summary>
        /// 核销方
        /// </summary>
        public string VerificationName { get; set; }

        /// <summary>
        /// 所属商户
        /// </summary>
        public string ShopNameList { get; set; }

        /// <summary>
        /// 有效期
        /// </summary>
        public string YXQ { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 券类型名称
        /// </summary>
        public string TypeName { get; set; }
    }
}
