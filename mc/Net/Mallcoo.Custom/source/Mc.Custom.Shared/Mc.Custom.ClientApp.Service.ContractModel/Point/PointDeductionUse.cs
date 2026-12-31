using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Point
{
    /// <summary>
    /// 积分抵现-扣除
    /// </summary>
    public class PointDeductionUseRequest : PointDeductionCheckRequest
    {
        /// <summary>
        /// 规则ID
        /// </summary>
        public long? RuleID { get; set; }
        ///// <summary>
        ///// 消费单号
        ///// </summary>
        //public string TransID { get; set; }
        /// <summary>
        /// 消费单号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 抵扣金额
        /// </summary>
        public double DeductionAmount { get; set; }
    }

    /// <summary>
    ///  积分抵现-扣除
    /// </summary>
    public class PointDeductionUseResponse : ResponseModel<PointDeductionUseResponseData>
    {

    }

    /// <summary>
    ///  积分抵现-扣除
    /// </summary>
    public class PointDeductionUseResponseData : PointDeductionCheckResponseData
    {

    }
}
