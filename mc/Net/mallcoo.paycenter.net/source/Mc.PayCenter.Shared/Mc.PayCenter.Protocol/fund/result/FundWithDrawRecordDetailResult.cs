using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.ShopPayAccount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 提现详情
    /// </summary>
    public class FundWithDrawRecordDetailResult
    {
        /// <summary>
        /// 支付渠道提现单号
        /// </summary>
        public string WithdrawOrderNo { get; set; }

        /// <summary>
        /// 提现订单号 
        /// </summary>
        public string OutOrderNo { get; set; }

        /// <summary>
        /// 相关账户信息
        /// </summary>
        public FundAccount FundAccount { get; set; }

        /// <summary>
        /// 提现备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 提现时间
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// 提现状态
        /// </summary>
        public FundWithdrawStatus State { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string FailDescription { get; set; }

        /// <summary>
        /// 最后更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 提现金额
        /// </summary>
        public decimal WithdrawAmount { get; set; }

        /// <summary>
        /// 提现手续费
        /// </summary>
        public decimal WithdrawFee { get; set; }

        /// <summary>
        /// 到账金额
        /// </summary>
        public decimal ReceiveAmount { get; set; }

    }

    /// <summary>
    /// 账户相关信息
    /// </summary>
    public class FundAccount
    {
        /// <summary>
        /// 银行类型
        /// </summary>
        public BankType BankType { get; set; }

        /// <summary>
        /// 银行卡信息
        /// </summary>
        public string BankCardNo { get; set; }
    }
}
