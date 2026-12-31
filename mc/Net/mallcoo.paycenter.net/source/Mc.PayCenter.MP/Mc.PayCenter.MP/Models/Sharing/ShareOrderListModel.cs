using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 分帐单实体
    /// </summary>
    public class ShareOrderListModel
    {
        public Pager<ShareOrderEntity> OrderList { get; set; }
    }

    public class ShareOrderEntity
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
        /// 分账渠道单号
        /// </summary>
        public string ChannelShareOrderId { get; set; }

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
        /// 分账类型描述
        /// </summary>
        public string ShareTypeDesc { get; set; }
        /// <summary>
        /// 分账收款商户号
        /// </summary>
        public string MchNo { get; set; }
        /// <summary>
        /// 分账收款方
        /// </summary>
        public string MchName { get; set; }
        /// <summary>
        /// 分账金额，转换为元
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 可退分账余额，转换为元
        /// </summary>
        public decimal RefundableAmonut { get; set; }
        /// <summary>
        /// 错误描述
        /// </summary>
        public string ErrMsg { get; set; }
        /// <summary>
        /// 是否显示错误
        /// </summary>
        public bool IsShowErr { get; set; }
        /// <summary>
        /// 分账状态
        /// </summary>
        public int ShareStatus { get; set; }

        /// <summary>
        /// 分账状态描述
        /// </summary>
        public string ShareStatusDesc { get; set; }
        /// <summary>
        /// 分账完成时间
        /// </summary>
        public string FinishTime { get; set; }
        /// <summary>
        /// 分账明细单号
        /// </summary>
        public string DetailId { get; set; }
        /// <summary>
        ///业务分账单号
        /// </summary>
        public string ShareOrderNo { get; set; }
        /// <summary>
        ///分账成功流水单号
        /// </summary>
        public string ShareSuccessFlowId { get; set; }
        /// <summary>
        /// 能否重试
        /// </summary>
        public bool IsCanRetry { get; set; }
    }
}