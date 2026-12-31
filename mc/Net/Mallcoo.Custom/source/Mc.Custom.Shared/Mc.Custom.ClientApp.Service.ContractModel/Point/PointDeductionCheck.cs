using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Point
{
    /// <summary>
    /// 积分抵现-预计算
    /// </summary>
    public class PointDeductionCheckRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 店铺ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 店铺名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        ///// <summary>
        ///// 规则ID
        ///// </summary>
        //public long? RuleID { get; set; }
    }

    /// <summary>
    ///  积分抵现-预计算
    /// </summary>
    public class PointDeductionCheckResponse : ResponseModel<PointDeductionCheckResponseData>
    {

    }

    /// <summary>
    ///  积分抵现-预计算
    /// </summary>
    public class PointDeductionCheckResponseData
    {
        /// <summary>
        /// 会员卡级
        /// </summary>
        public string CardTitle { get; set; }
        /// <summary>
        /// 剩余积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 积分抵现规则ID
        /// </summary>
        public long RuleID { get; set; }
        /// <summary>
        /// 积分抵现规则名称
        /// </summary>
        public string RuleTitle { get; set; }
        /// <summary>
        /// 最低抵扣金额
        /// </summary>
        public double DeductionAmountMin { get; set; }
        /// <summary>
        /// 抵扣金额
        /// </summary>
        public double DeductionAmount { get; set; }
        /// <summary>
        /// 最低使用积分
        /// </summary>
        public double UseBonusMin { get; set; }
        /// <summary>
        /// 使用积分
        /// </summary>
        public double UseBonus { get; set; }
        /// <summary>
        /// 抵现比率
        /// </summary>
        public double CashInRatio { get; set; }
    }
}
