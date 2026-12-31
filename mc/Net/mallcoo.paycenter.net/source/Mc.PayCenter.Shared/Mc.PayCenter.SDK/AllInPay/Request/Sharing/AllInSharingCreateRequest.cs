using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.Sharing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.AllInPay.Request.Subsidy
{
    /// <summary>
    /// 请求分账API
    /// </summary>
    public class AllInSharingCreateRequest
    {
        /// <summary>
        /// 集团商户号
        /// </summary>
        public string OrgId { get; set; }

        /// <summary>
        /// 实际交易的商户号
        /// </summary>
        public string MerchantId { get; set; }

        /// <summary>
        /// 平台分配的APPID
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 分账的收款商户号
        /// </summary>
        public string RecMchId { get; set; }

        /// <summary>
        /// 分账申请单号
        /// </summary>
        public string FlowId { get; set; }

        /// <summary>
        /// 分账金额，单位为分，只能为整数，不能超过下单时候的最大补差金额
        /// </summary>
        public long TransferAmount { get; set; }

        /// <summary>
        /// 分账备注描述
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 分账结果通知地址, 转账成功或者失败将发起通知
        /// </summary>
        public string NotifyUrl { get; set; }

        /// <summary>
        /// 渠道
        /// </summary>
        public string Channel { get; set; }

        public AllInSharingCreateRequest(AllInSharingAccount account)
        {
            OrgId = account.OrgId;
        }

        public AllInSharingCreateRequest(SharingCombineProfitOrder order, AllInSharingAccount account)
        {
            TransferAmount = order.RefundableAmonut;
            Remark = order.Description;
            OrgId = account.OrgId;
            Channel = order.SharingChannel.ToString();
        }
    }
}
