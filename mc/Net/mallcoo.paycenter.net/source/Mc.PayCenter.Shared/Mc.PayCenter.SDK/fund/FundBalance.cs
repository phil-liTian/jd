using Mc.PayCenter.Enum.ShopPayAccount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 实时余额查询
    /// </summary>
    public class FundBalance
    {
        /// <summary>
        /// 可用余额
        /// </summary>
        public decimal available_amount { get; set; }

        /// <summary>
        /// 不可用余额
        /// </summary>
        public decimal pending_amount { get; set; }

        /// <summary>
        /// 银行卡
        /// </summary>
        public string BankCardNo { get; set; }

        /// <summary>
        /// 银行卡类型
        /// </summary>
        public BankType BankType { get; set; }

        /// <summary>
        /// 保证金
        /// </summary>
        public decimal DepositAmount { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// 是否可以提现
        /// </summary>
        public bool CanWithdrawal { get; set; }

        /// <summary>
        /// 是否能获取余额
        /// </summary>
        public bool CanGetAmount { get; set; }

        /// <summary>
        /// 是否能获取资金明细
        /// </summary>
        public bool CanGetFundDetail { get; set; }

        /// <summary>
        /// 显示资金卡片文字内容，当前判断逻辑为无法获取资金明细的时候，显示此文案
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 是否能获取收款详情
        /// </summary>
        public bool CanGetPaymentDetail { get; set; }
        /// <summary>
        /// 是否能获取到账金额
        /// </summary>
        public bool CanGetReceivedAmount { get; set; }
        /// <summary>
        /// 到账金额
        /// </summary>
        public decimal ReceivedAmount { get; set; }

        /// <summary>
        /// 是否能获取手续费账单
        /// </summary>
        public bool CanGetInvoiceDetail { get; set; }
        /// <summary>
        /// 是否能获取资金出境详情
        /// </summary>
        public bool CanGetFundOverseaDetail { get; set; }
        /// <summary>
        /// 可出境金额
        /// </summary>
        public decimal FundOverseaAmount { get; set; }

    }
}
