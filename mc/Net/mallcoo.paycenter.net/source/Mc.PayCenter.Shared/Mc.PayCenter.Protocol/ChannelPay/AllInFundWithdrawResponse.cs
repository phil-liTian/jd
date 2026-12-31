using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.PayCenter.Protocol.ChannelPay
{
    /// <summary>
    /// 通联支付 提现 接口返回
    /// </summary>
    public class AllInFundWithdrawResponse
    {
        /// <summary>
        /// 参数使用类型 ParamsUserTypeEnum
        /// </summary>
        public int? ParamsUseType { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>
        public string MerchantId { get; set; }

        /// <summary>
        /// 付款商户外部商户号
        /// </summary>
        public string ExternalCode { get; set; }

        /// <summary>
        /// 小程序的appId
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 机构ID
        /// </summary>
        public string OrgId { get; set; }

        /// <summary>
        /// 提现申请单号
        /// </summary>
        public string FlowId { get; set; }

        /// <summary>
        /// 提现流水编号
        /// </summary>
        public string WithdrawTId { get; set; }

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
        /// 提现金额
        /// </summary>
        public long WithdrawAmount { get; set; }

        /// <summary>
        /// 手续费
        /// </summary>
        public long Fee { get; set; }

        /// <summary>
        /// 提现状态 1，提现中  3，提现失败  2 提现成功
        /// </summary>
        public int WithdrawStatus { get; set; }

        /// <summary>
        /// 提现状态描述
        /// </summary>
        public string WithdrawStatusDesc { get; set; }

        /// <summary>
        /// 提现结果通知地址
        /// </summary>
        public string NotifyUrl { get; set; }

        /// <summary>
        /// 摘要
        /// </summary>
        public string Summary { get; set; }

        /// <summary>
        /// 成功通知返回内容
        /// </summary>
        public string NotifyBackContent { get; set; }

        /// <summary>
        /// 通知返回类型
        /// </summary>
        public int? NotifyBackType { get; set; }

    }
}
