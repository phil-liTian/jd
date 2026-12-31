using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 商户资金收支查询结果
    /// </summary>
    public class FundReceiptExpenseQueryResult
    {
        /// <summary>
        /// 月收支数据详情
        /// </summary>
        public ReceiptExpenseDetail MonthReceiptExpense { get; set; }

        /// <summary>
        /// 日收支数据详情
        /// </summary>
        public ReceiptExpenseDetail DayReceiptExpense { get; set; }

    }

    /// <summary>
    /// 收支详情数据
    /// </summary>
    public class ReceiptExpenseDetail
    {
        /// <summary>
        /// 收款数量
        /// </summary>
        public long ReceiptCount { get; set; }
        /// <summary>
        /// 收款金额
        /// </summary>
        public decimal ReceiptAmount { get; set; }
        /// <summary>
        /// 支出数量
        /// </summary>
        public long ExpenseCount { get; set; }
        /// <summary>
        /// 支出金额
        /// </summary>
        public decimal ExpenseAmount { get; set; }
    }

}
