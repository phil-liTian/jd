using Mc.MemberPro.ContractModel.ClientApp.Public;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.MemberPro.Enum.Member;
using Mc.MemberPro.Enum;

namespace Mc.MemberPro.ContractModel.ClientApp.Public
{
    /// <summary>
    /// 付费会员规格
    /// </summary>
    public class PriceSpec
    {
        /// <summary>
        /// 规格唯一ID
        /// </summary>
        public long ID { get; set; }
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
        public DateTime FixedDateBegin { get; set; }

        /// <summary>
        /// 固定日期[结束]
        /// </summary>
        public DateTime FixedDateEnd { get; set; }
        #endregion

        /// <summary>
        /// 有效期文字描述
        /// </summary>
        public string ValidDateDesc { get; set; }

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
        /// 状态（冻结或禁用|0，正常或启用|1）
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 逻辑删除
        /// </summary>
        public bool Del { get; set; }

        /// <summary>
        /// 生效开始时间
        /// </summary>
        public DateTime? Active_StartTime { get; set; }

        /// <summary>
        /// 生效结束时间
        /// </summary>
        public DateTime? Active_EndTime { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime? Event_StartTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime? Event_EndTime { get; set; }

        /// <summary>
        /// 每人限购次数
        /// </summary>
        public int SaleCountLimit { get; set; }

        /// <summary>
        /// 总限购次数
        /// </summary>
        public int SumSaleLimit { get; set; }

        /// <summary>
        /// 限制 1.初次开通可用 2. 续费可用 3.切换卡级 4.激活
        /// </summary>
        public List<SaleScopeLimitType> SaleScopeLimits { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }

        #endregion  

        /// <summary>
        /// 此规格对应的付费会员生效时间
        /// </summary>
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 此规格对应的付费会员失效时间
        /// </summary>
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 是否活动区间内
        /// </summary>
        public bool isUnderEvent { get; set; }

        /// <summary>
        /// 是否首次开通可用限制 
        /// </summary>
        public bool isFirstTimeLimit { get; set; }

        /// <summary>
        /// 是否续费可用限制
        /// </summary>
        public bool isRenewLimit { get; set; }

        /// <summary>
        /// 是否可以卡级切换
        /// </summary>
        public bool canExchangeCard { get; set; }

        /// <summary>
        /// 是否激活可用
        /// </summary>
        public bool IsActivate { get; set; }

        /// <summary>
        /// 用户是否可以购买此规格
        /// </summary>
        public bool CanBuy { get; set; }

        /// <summary>
        /// 用户不能购买此规格的原因
        /// </summary>
        public string BuyErrorMessage { get; set; }

        /// <summary>
        /// 是否购买次数不足-每人购买次数-限购
        /// </summary>
        public bool isSaleCountLimit { get; set; }

        /// <summary>
        /// 是否购买次数不足-总购买次数-限购
        /// </summary>
        public bool IsSumSaleLimit { get; set; }

        /// <summary>
        /// 无效的兑换码规格
        /// </summary>
        public bool isValidSku { get; set; }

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
}
