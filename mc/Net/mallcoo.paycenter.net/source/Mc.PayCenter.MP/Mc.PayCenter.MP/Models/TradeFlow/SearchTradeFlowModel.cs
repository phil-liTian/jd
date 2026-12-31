using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.TradeFlow
{
    /// <summary>
    /// 交易成功交易流水查询实体
    /// </summary>
    public class SearchTradeFlowModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// key
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 应用类型
        /// </summary>
        public int PayTarget { get; set; }

        /// <summary>
        /// 第三方ID
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// 交易开始时间
        /// </summary>
        public DateTime? StartTradeTime { get; set; }

        /// <summary>
        /// 交易结束时间
        /// </summary>
        public DateTime? EndTradeTime { get; set; }

    }
}