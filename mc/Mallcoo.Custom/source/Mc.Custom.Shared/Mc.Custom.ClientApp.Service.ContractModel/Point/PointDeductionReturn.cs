using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Point
{
    /// <summary>
    /// 积分抵现-退回
    /// </summary>
    public class PointDeductionReturnRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 退单号
        /// </summary>
        public string TransID { get; set; }
        /// <summary>
        /// 店铺ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 积分抵扣的消费单号
        /// </summary>
        public string TradeSerialNo { get; set; }
    }
    /// <summary>
    ///  积分抵现-退回
    /// </summary>
    public class PointDeductionReturnResponse : ResponseModel<PointDeductionReturnResponseData>
    {

    }

    /// <summary>
    ///  积分抵现-退回
    /// </summary>
    public class PointDeductionReturnResponseData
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
        /// 抵扣金额
        /// </summary>
        public double DeductionAmount { get; set; }
        /// <summary>
        /// 使用积分
        /// </summary>
        public double UseBonus { get; set; }
    }

}
