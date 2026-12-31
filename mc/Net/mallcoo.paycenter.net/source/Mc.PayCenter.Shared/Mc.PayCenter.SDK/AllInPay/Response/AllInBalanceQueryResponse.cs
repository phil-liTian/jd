using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.AllInPay.Response
{
    /// <summary>
    /// 请求余额API
    /// </summary>
    public class AllInBalanceQueryResponse : AllInPayBaseResponse
    {
        /// <summary>
        /// 余额的商户号
        /// </summary>
        public string MerchantId { get; set; }

        /// <summary>
        /// 余额的外部商户号
        /// </summary>
        public string ExternalMerchantId { get; set; }

        /// <summary>
        /// 应用ID，平台分配的APPID
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 机构ID，实际交易的机构ID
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
        /// 账户来源  11，大B  13，店铺 49，外部分佣方
        /// </summary>
        public string ReferenceType { get; set; }

        /// <summary>
        /// 店铺名
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 余额，和云商通余额保持一致
        /// </summary>
        public long Balance { get; set; }

        /// <summary>
        /// 冻结金额，和云商通冻结金额保持一致
        /// </summary>
        public long FrozenBalance { get; set; }

        /// <summary>
        /// 可用余额，当前余额 – 当前冻结金额 + 今日退款金额 – 今日代付金额 
        /// </summary>
        public long AvailableBalance { get; set; }

        /// <summary>
        /// 可提现金额，根据T/D+n,推算出n - 1天前的余额 + 该天的退款金额– 该天的代付金额 - 当前冻结金额
        /// </summary>
        public long WithdrawBalance { get; set; }
    }
}
