using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.Subsidies;

namespace Mc.PayCenter.SDK.AllInPay.Request.Subsidy
{
    /// <summary>
    /// 请求补差API
    /// </summary>
    public class AllInSubsidyCreateRequest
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
        /// 补差的收款商户号
        /// </summary>
        public string RecMchId { get; set; }

        /// <summary>
        /// 补差申请单号
        /// </summary>
        public string FlowId { get; set; }

        /// <summary>
        /// 补差金额，单位为分，只能为整数，不能超过下单时候的最大补差金额
        /// </summary>
        public long TransferAmount { get; set; }

        /// <summary>
        /// 补差备注描述
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 补差结果通知地址, 转账成功或者失败将发起通知
        /// </summary>
        public string NotifyUrl { get; set; }

        /// <summary>
        /// 渠道
        /// </summary>
        public string Channel { get; set; }

        public AllInSubsidyCreateRequest(AllInSharingAccount account)
        {
            OrgId = account.OrgId;
        }
        public AllInSubsidyCreateRequest(SubsidyCombineOrder order, AllInSharingAccount account)
        {
            FlowId = order.SubsidyProfitFlowId;
            TransferAmount = order.CanReturnSubsidyAmount;
            Remark = order.Description;
            OrgId = account.OrgId;
            Channel = order.SharingChannel.ToString();
        }
    }
}
