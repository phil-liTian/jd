using Raven.Rpc.IContractModel;
using System;

namespace Mc.Custom.ClientApp.Service.ContractModel.HT
{
    /// <summary>
    /// 
    /// </summary>
    public class RechargeRequest : RequestModel
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 支付成功URL
        /// </summary>
        public string CallbackUrl { get; set; }
    }

    public class RechargeModel
    {
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderID { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }
    }

    /// <summary>
    /// 充值列表
    /// </summary>
    public class RechargeListModel
    {
        /// <summary>
        /// 金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 充值时间
        /// </summary>
        public DateTime? PayTime { get; set; }
        /// <summary>
        /// 充值时间
        /// </summary>
        public DateTime? RechargeTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class RechargeListRequest : RequestModel
    {
        public long MallId { get; set; }
        public long Uid { get; set; }
        public int PageSize { get; set; }
        public int PageIndex { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class PayOrderDetailRequest : RequestModel
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string OrderNo { get; set; }
    }

    public class PayOrderDetailModel
    {
        /// <summary>
        /// 
        /// </summary>
        public int PayStatus { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal Amount { get; set; }
    }
}
