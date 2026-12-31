using Mc.MemberPro.Enum;
using Mc.MemberPro.Enum.Member;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 付费会员 价格规格
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PriceSpec : BaseMallEntity
    {
        /// <summary>
        /// 原价
        /// </summary>
        public double OriginalPrice { get; set; }
        /// <summary>
        /// 参考价（实际价值，用于定价参考，C端不展示）
        /// </summary>
        public double ReferencePrice { get; set; }

        /// <summary>
        /// 现金额（“付费会员价格”）
        /// </summary>
        public double CashPrice { get; set; }

        /// <summary>
        /// 积分额
        /// </summary>
        public double BonusPrice { get; set; }

        /// <summary>
        /// 有效期类别
        /// </summary>
        public IndateType IndateType { get; set; }

        #region 相对有效期【IndateType.RelativeCycle】
        /// <summary>
        /// 有效期（周期）
        /// </summary>
        public ValidDate ValidDate { get; set; }
        #endregion

        #region 固定日期【IndateType.Fixed】
        /// <summary>
        /// 固定日期[开始]
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FixedDateBegin { get; set; }

        /// <summary>
        /// 固定日期[结束]
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FixedDateEnd { get; set; }
        #endregion


        #region 二期新增字段

        /// <summary>
        /// 价格规格名称
        /// </summary>
        public string PriceSpecName { get; set; }

        /// <summary>
        /// 是否C端售卖 否false|是true
        /// </summary>
        public bool IsSaleOnClient { get; set; }

        /// <summary>
        /// 可购买开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? Active_StartTime { get; set; }

        /// <summary>
        /// 可购买结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? Active_EndTime { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? Event_StartTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? Event_EndTime { get; set; }

        /// <summary>
        /// 每人限购限购次数
        /// </summary>
        public int SaleCountLimit { get; set; }

        /// <summary>
        /// 总购买次数限制
        /// </summary>
        public int SumSaleLimit { get; set; }

        /// <summary>
        /// 限制 1.初次开通可用 2. 续费可用，3.切换卡级，4.激活
        /// </summary>
        public List<SaleScopeLimitType> SaleScopeLimits { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }

        #endregion

        #region 三期 支持卡级 新增字段

        /// <summary>
        /// 卡级ID
        /// </summary>
        public long CardLevelID { get; set; }

        #endregion

        /// <summary>
        /// 标签
        /// </summary>
        public string Tag { get; set; }
    }

    /// <summary>
    /// 有效期
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ValidDate
    {
        public int Year { get; set; }
        public int Month { get; set; }

        public int Quarter { get; set; }

        public int Day { get; set; }
    }
}
