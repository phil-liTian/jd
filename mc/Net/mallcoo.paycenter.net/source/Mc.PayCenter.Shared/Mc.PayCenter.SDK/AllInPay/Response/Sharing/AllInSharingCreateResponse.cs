using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.AllInPay.Response.Subsidy
{
    /// <summary>
    /// 请求补差API
    /// </summary>
    public class AllInSharingCreateResponse : AllInPayBaseResponse
    {
        /// <summary>
        /// 付款商户号
        /// </summary>
        public string MerchantId { get; set; }

        /// <summary>
        /// 付款商户外部商户号
        /// </summary>
        public string ExternalCode { get; set; }

        /// <summary>
        /// 应用ID
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 机构ID
        /// </summary>
        public string OrgId { get; set; }

        /// <summary>
        /// 转账申请单号
        /// </summary>
        public string FlowId { get; set; }

        /// <summary>
        /// 转账流水编号，通联返回的转账交易流水号
        /// </summary>
        public string TransferTId { get; set; }

        /// <summary>
        /// 付款账户Id
        /// </summary>
        public string AccountUserId { get; set; }

        /// <summary>
        /// 付款账户名称
        /// </summary>
        public string AccountName { get; set; }

        /// <summary>
        /// 付款账户集编号
        /// </summary>
        public string AccountSetNo { get; set; }

        /// <summary>
        /// 付款账户来源
        /// </summary>
        public int? ReferenceType { get; set; }

        /// <summary>
        /// 付款店铺名
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 收款商户号
        /// </summary>
        public string OppositionCusId { get; set; }

        /// <summary>
        /// 收款商户外部商户号
        /// </summary>
        public string OppositionExternalCode { get; set; }

        /// <summary>
        /// 收款账户Id
        /// </summary>
        public string OppositionAccountUserId { get; set; }

        /// <summary>
        /// 收款账户集编号
        /// </summary>
        public string OppositionAccountSetNo { get; set; }

        /// <summary>
        /// 收款账户来源
        /// </summary>
        public int? OppositionReferenceType { get; set; }

        /// <summary>
        /// 收款店铺名
        /// </summary>
        public string OppositionShopName { get; set; }

        /// <summary>
        /// 收款账户名称
        /// </summary>
        public string OppositionAccountName { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 转账金额
        /// </summary>
        public long? TransferAmount { get; set; }

        /// <summary>
        /// 转账状态 1，转账中 2，交易成功 3，转账失败
        /// </summary>
        public int TransferStatus { get; set; }

        /// <summary>
        /// 转账状态描述
        /// </summary>
        public string TransferStatusDesc { get; set; }
    }
}
