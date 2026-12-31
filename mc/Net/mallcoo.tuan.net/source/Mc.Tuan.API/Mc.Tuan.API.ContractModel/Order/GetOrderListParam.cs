using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Tuan.API.ContractModel.Order
{
    /// <summary>
    /// 查询商场团购订单入参
    /// </summary>
    public class GetOrderListParam : RequestModel
    {
        /// <summary>
        /// 默认查询订单【1、查订单；2、查退单】
        /// </summary>
        public int SearchType { get; set; } = 1;

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 主数据Id
        /// </summary>
        public string MainID { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderID { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderItemID { get; set; }
        /// <summary>
        /// 查询数量
        /// </summary>
        public int Count { get; set; } = 20;

        /// <summary>
        /// 最后一次返回的ID
        /// </summary>
        public string PreviousID { get; set; }
        /// <summary>
        /// 支付开始时间
        /// </summary>
        public DateTime? PayStartTime { get; set; }
        /// <summary>
        /// 支付结束时间
        /// </summary>
        public DateTime? PayEndTime { get; set; }
        /// <summary>
        /// 团购ID
        /// </summary>
        public long TuanID { get; set; }
    }
}
