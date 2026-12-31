using Mc.Incentive.Entity;
using System;
using System.Collections.Generic;
using Mc.CouponCenter.Enum;

namespace Mc.Incentive.MP.WebSite
{
    /// <summary>
    /// 编辑赠送内容返回数据
    /// </summary>
    public class EditIncentiveModel
    {
        /// <summary>
        /// 高级规则列表
        /// </summary>
        public List<IncentiveAdvancedRule> IncentiveAdvancedRule { get; set; }

        /// <summary>
        /// 抽奖列表
        /// </summary>
        public List<SelLotteryModel> LotteryList { get; set; }

        /// <summary>
        /// 券列表
        /// </summary>
        public List<SelCouponModel> CouponList { get; set; }

    }

    /// <summary>
    /// 选择的抽奖
    /// </summary>
    public class SelLotteryModel
    {
        /// <summary>
        /// 高级规则ID
        /// </summary>
        public long AdvancedRuleID { get; set; }

        /// <summary>
        /// 抽奖ID
        /// </summary>
        public long BIID { get; set; }

        /// <summary>
        /// 抽奖名称(Lottery.BasicInformation.Name)
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 赠送的抽奖机会数量
        /// </summary>
        public int SendCount { get; set; }

        /// <summary>
        /// 类型名称
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 有效开始日期
        /// </summary>
        public DateTime StartValidityTime { get; set; }

        /// <summary>
        /// 有效结束日期
        /// </summary>
        public DateTime EndValidityTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public string StateDesc { get; set; }
    }

    /// <summary>
    /// 选择的卡券
    /// </summary>
    public class SelCouponModel
    {
        /// <summary>
        /// 投放ID
        /// </summary>
        public long PutID { get; set; }

        /// <summary>
        /// 券规则ID(Coupon.CardVoucherRule._id)
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券规则名称(Coupon.CardVoucherRule.Name)
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 卡券类型（Coupon.CardVoucherRule.Type）
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 每次发放数量
        /// </summary>
        public int SendCount { get; set; }
        
        /// <summary>
        /// 券编号
        /// </summary>
        public string CardVoucherNo { get; set; }

        /// <summary>
        /// 券库存
        /// </summary>
        public long StoreCount { get; set; }

        /// <summary>
        /// 可用库存
        /// </summary>
        public long StoreOverCount { get; set; }

        /// <summary>
        /// 投放量
        /// </summary>
        public long PutStoreCount { get; set; }

        /// <summary>
        /// 发放方
        /// </summary>
        public string GrantName { get; set; }

        /// <summary>
        /// 是否支持口令验证
        /// </summary>
        public bool IsSupportPwd { get; set; }



    }

}