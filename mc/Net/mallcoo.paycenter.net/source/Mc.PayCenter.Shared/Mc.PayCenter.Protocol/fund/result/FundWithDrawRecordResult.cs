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
    /// 提现记录
    /// </summary>
    public class FundWithDrawRecordResult
    {
        /// <summary>
        /// 提现记录
        /// </summary>
        public List<FundWithDrawRecord> FundWithDrawRecord { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class FundWithDrawRecord
    {
        /// <summary>
        /// 本提现记录，用户在查询详情中使用
        /// </summary>
        public string RecordId { get; set; }

        /// <summary>
        /// 微信提现订单号
        /// </summary>
        public string WithdrawNo { get; set; }

        /// <summary>
        /// 银行类型
        /// </summary>
        public BankType BankType { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 银行卡号
        /// </summary>
        public string BankCardNo { get; set; }

        /// <summary>
        /// 提现状态，注意这个状态是提现的状态，并非是实际业务返回的状态
        /// </summary>
        public FundWithdrawStatus State { get; set; }
    }
}
