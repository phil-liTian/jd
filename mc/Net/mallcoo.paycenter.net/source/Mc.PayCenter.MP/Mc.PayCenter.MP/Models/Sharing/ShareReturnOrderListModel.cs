using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 分账回退单列表实体
    /// </summary>
    public class ShareReturnOrderListModel
    {
        public Pager<ShareReturnOrderEntity> OrderList { get; set; }
    }

    public class ShareReturnOrderEntity
    {
        /// <summary>
        /// 支付中心分账单号
        /// </summary>
        public string ShareOrderId { get; set; }
        /// <summary>
        /// 商场mallid
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 支付中心分账退款单号
        /// </summary>
        public string ShareReturnId { get; set; }

        /// <summary>
        /// 支付中心退款单号
        /// </summary>
        public string RefundOrderId { get; set; }

        /// <summary>
        /// 支付渠道描述
        /// </summary>
        public string ChannelDesc { get; set; }

        /// <summary>
        /// 支付中心订单
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 第三方支付单号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 分账收款方类型描述
        /// </summary>
        public string AccountTypeDesc { get; set; }
        /// <summary>
        /// 分账回退类型描述
        /// </summary>
        public string ReturnTypeDesc { get; set; }
        /// <summary>
        /// 分账退款商户号
        /// </summary>
        public string ReturnMchNo { get; set; }
        /// <summary>
        /// 分账回退金额，转换为元
        /// </summary>
        public decimal ReturnAmount { get; set; }
        /// <summary>
        /// 错误描述
        /// </summary>
        public string ErrMsg { get; set; }
        /// <summary>
        /// 是否显示错误
        /// </summary>
        public bool IsShowErr { get; set; }
        /// <summary>
        /// 分账回退状态
        /// </summary>
        public int ShareReturnStatus { get; set; }

        /// <summary>
        /// 分账回退状态描述
        /// </summary>
        public string ReturnStatusDesc { get; set; }
        /// <summary>
        /// 分账回退完成时间
        /// </summary>
        public string FinishTime { get; set; }
    }
}