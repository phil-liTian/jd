using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.PayCenter.Protocol.ChannelPay
{
    /// <summary>
    /// 获取通联账户余额
    /// </summary>
    public class GetAllInPayBalanceResponse
    {
        /// <summary>
        /// 商户号
        /// </summary>
        public string CusId { get; set; }

        /// <summary>
        /// 外部商户号
        /// </summary>
        public string ExternalMerchantId { get; set; }

        /// <summary>
        /// 小程序的appId
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 机构ID
        /// </summary>
        public string OrgId { get; set; }

        /// <summary>
        /// 账户Id
        /// </summary>
        public string AccountUserId { get; set; }

        /// <summary>
        /// 账户名称
        /// </summary>
        public string AccountName { get; set; }

        /// <summary>
        /// 账户集编号
        /// </summary>
        public string AccountSetNo { get; set; }

        /// <summary>
        /// 账户来源
        /// </summary>
        public string ReferenceType { get; set; }

        /// <summary>
        /// 店铺名
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 余额
        /// </summary>
        public long? Balance { get; set; }

        /// <summary>
        /// 冻结金额
        /// </summary>
        public long? FrozenBalance { get; set; }

        /// <summary>
        /// 可用余额
        /// </summary>
        public long? AvailableBalance { get; set; }

        /// <summary>
        /// 可提现金额
        /// </summary>
        public long? WithdrawBalance { get; set; }
    }
}
