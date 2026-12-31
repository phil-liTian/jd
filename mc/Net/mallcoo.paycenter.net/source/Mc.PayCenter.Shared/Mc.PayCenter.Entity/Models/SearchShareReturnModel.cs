using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Models
{
    /// <summary>
    /// 分账回退单查询实体
    /// </summary>
    public class SearchShareReturnModel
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
        /// 分账退款商户号
        /// </summary>
        public string ReturnMchNo { get; set; }
        /// <summary>
        /// 分账退款方(商户名称)
        /// </summary>
        public string ReturnMchName { get; set; }
        /// <summary>
        /// 分账接收方类型
        /// </summary>
        public MerchantAccountType AccountType { get; set; }
        /// <summary>
        /// 分账类型
        /// </summary>
        public ShareProfitReturnType ShareReturnType { get; set; }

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
        /// 分账回退状态
        /// </summary>
        public ShareProfitReturnStatus Status { get; set; }
    }
}
