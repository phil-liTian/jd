using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 分账单请求参数
    /// </summary>
    public class ShareOrderListRequest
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
        /// 分账收款商户号
        /// </summary>
        public string MchNo { get; set; }
        /// <summary>
        /// 分账接收方名称
        /// </summary>
        public string MchName { get; set; }
        /// <summary>
        /// 分账接收方类型
        /// </summary>
        public MerchantAccountType AccountType { get; set; }
        /// <summary>
        /// 分账类型
        /// </summary>
        public ProfitShareType ShareType { get; set; }

        /// <summary>
        /// 分账渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 第三方支付单号
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        ///支付单号
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 分账状态
        /// </summary>
        public SharingProfitStatus Status { get; set; }
        /// <summary>
        ///业务分账单号
        /// </summary>
        public string ShareOrderNo { get; set; }
        /// <summary>
        ///分账流水单号
        /// </summary>
        public string ShareFlowId { get; set; }
    }
}